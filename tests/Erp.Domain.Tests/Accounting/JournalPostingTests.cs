using NewDotnetErp.Domain.Accounting;

namespace NewDotnetErp.Domain.Tests.Accounting;

public sealed class JournalPostingTests
{
    private static JournalEntry BalancedEntry()
    {
        var entry = JournalEntry.Create(new DateOnly(2026, 10, 1), "Capital");
        entry.AddLine("111", new Money(100m, "VND"), Money.Zero());
        entry.AddLine("411", Money.Zero(), new Money(100m, "VND"));
        return entry;
    }

    [Fact]
    public void PostingLocksLinesAndEmitsOneEvent()
    {
        var entry = BalancedEntry();
        entry.Post();

        Assert.Equal(JournalEntryStatus.Posted, entry.Status);
        Assert.IsType<JournalEntryPosted>(Assert.Single(entry.DomainEvents));
        Assert.Throws<InvalidOperationException>(() => entry.AddLine("111", new Money(1m, "VND"), Money.Zero()));
        Assert.Throws<InvalidOperationException>(() => entry.Post());
        Assert.Equal(2, entry.Lines.Count);
        Assert.Single(entry.DomainEvents);
    }

    [Fact]
    public void FailedPostHasNoStateOrEventSideEffects()
    {
        var entry = JournalEntry.Create(new DateOnly(2026, 10, 1), "Unbalanced");
        entry.AddLine("111", new Money(100m, "VND"), Money.Zero());
        entry.AddLine("411", Money.Zero(), new Money(99m, "VND"));

        Assert.Throws<InvalidOperationException>(() => entry.Post());
        Assert.Equal(JournalEntryStatus.Draft, entry.Status);
        Assert.Empty(entry.DomainEvents);
        entry.AddLine("411", Money.Zero(), new Money(1m, "VND"));
        entry.Post();
        Assert.Equal(JournalEntryStatus.Posted, entry.Status);
    }

    [Fact]
    public void ReversalSwapsSidesWithoutEditingOriginalLines()
    {
        var entry = BalancedEntry();
        entry.Post();
        var originalLines = entry.Lines.ToArray();
        entry.DequeueDomainEvents();

        var reversal = entry.Reverse(new DateOnly(2026, 10, 2), "Cancel capital");

        Assert.NotEqual(entry.Id, reversal.Id);
        Assert.Equal(entry.Id, reversal.ReversesEntryId);
        Assert.Equal(JournalEntryStatus.Reversed, entry.Status);
        Assert.Equal(JournalEntryStatus.Posted, reversal.Status);
        Assert.Equal(originalLines, entry.Lines.ToArray());
        Assert.Equal(originalLines.Select(x => x.Debit), reversal.Lines.Select(x => x.Credit));
        Assert.Equal(originalLines.Select(x => x.Credit), reversal.Lines.Select(x => x.Debit));
        Assert.Equal(originalLines.Select(x => x.AccountCode), reversal.Lines.Select(x => x.AccountCode));
        reversal.ValidateBalanced();
        Assert.IsType<JournalEntryReversed>(Assert.Single(entry.DomainEvents));
        Assert.Throws<InvalidOperationException>(() => entry.Reverse(new DateOnly(2026, 10, 2), "Duplicate"));
        Assert.Throws<InvalidOperationException>(() => reversal.AddLine("111", new Money(1m, "VND"), Money.Zero()));
    }

    [Fact]
    public void InvalidReversalDoesNotCancelOriginal()
    {
        var entry = BalancedEntry();
        entry.Post();
        entry.DequeueDomainEvents();

        Assert.Throws<ArgumentException>(() => entry.Reverse(new DateOnly(2026, 10, 2), " "));
        Assert.Equal(JournalEntryStatus.Posted, entry.Status);
        Assert.Empty(entry.DomainEvents);
    }

    [Fact]
    public void DraftCannotBeReversed()
    {
        var entry = BalancedEntry();
        Assert.Throws<InvalidOperationException>(() => entry.Reverse(new DateOnly(2026, 10, 2), "Invalid"));
        Assert.Equal(JournalEntryStatus.Draft, entry.Status);
        Assert.Empty(entry.DomainEvents);
    }

    [Theory]
    [InlineData("", "VND")]
    [InlineData("VND", "")]
    [InlineData("VND", "USD")]
    public void InvalidLineCurrencyLeavesNoLines(string debitCurrency, string creditCurrency)
    {
        var entry = JournalEntry.Create(new DateOnly(2026, 10, 1), "Currency validation");
        var error = Record.Exception(() => entry.AddLine("111", new Money(100m, debitCurrency), Money.Zero(creditCurrency)));
        Assert.NotNull(error);
        Assert.True(error is ArgumentException or InvalidOperationException);
        Assert.Empty(entry.Lines);
    }

    [Fact]
    public void DifferentCurrencyOnALaterLineIsRejected()
    {
        var entry = JournalEntry.Create(new DateOnly(2026, 10, 1), "Mixed currency");
        entry.AddLine("111", new Money(100m, "VND"), Money.Zero());
        Assert.Throws<InvalidOperationException>(() => entry.AddLine("411", Money.Zero("USD"), new Money(100m, "USD")));
        Assert.Single(entry.Lines);
    }
}
