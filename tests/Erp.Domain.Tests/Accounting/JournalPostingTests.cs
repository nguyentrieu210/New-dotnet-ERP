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
    public void Posting_locks_lines_and_emits_one_event()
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
    public void Failed_post_has_no_state_or_event_side_effects()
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
    public void Reversal_swaps_sides_without_editing_original_lines()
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
    public void Invalid_reversal_does_not_cancel_original()
    {
        var entry = BalancedEntry();
        entry.Post();
        entry.DequeueDomainEvents();

        Assert.Throws<ArgumentException>(() => entry.Reverse(new DateOnly(2026, 10, 2), " "));
        Assert.Equal(JournalEntryStatus.Posted, entry.Status);
        Assert.Empty(entry.DomainEvents);
    }

    [Fact]
    public void Draft_cannot_be_reversed()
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
    public void Invalid_line_currency_leaves_no_lines(string debitCurrency, string creditCurrency)
    {
        var entry = JournalEntry.Create(new DateOnly(2026, 10, 1), "Currency validation");
        var error = Record.Exception(() => entry.AddLine("111", new Money(100m, debitCurrency), Money.Zero(creditCurrency)));
        Assert.NotNull(error);
        Assert.True(error is ArgumentException or InvalidOperationException);
        Assert.Empty(entry.Lines);
    }

    [Fact]
    public void Different_currency_on_a_later_line_is_rejected()
    {
        var entry = JournalEntry.Create(new DateOnly(2026, 10, 1), "Mixed currency");
        entry.AddLine("111", new Money(100m, "VND"), Money.Zero());
        Assert.Throws<InvalidOperationException>(() => entry.AddLine("411", Money.Zero("USD"), new Money(100m, "USD")));
        Assert.Single(entry.Lines);
    }
}
