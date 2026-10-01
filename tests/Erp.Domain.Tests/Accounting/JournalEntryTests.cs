using NewDotnetErp.Domain.Accounting;

namespace NewDotnetErp.Domain.Tests.Accounting;

public sealed class JournalEntryTests
{
    [Fact]
    public void Balanced_entry_is_accepted()
    {
        var entry = JournalEntry.Create(new DateOnly(2026, 10, 1), "Opening capital");
        entry.AddLine("111", new Money(100_000m, "VND"), Money.Zero());
        entry.AddLine("411", Money.Zero(), new Money(100_000m, "VND"));

        entry.ValidateBalanced();
    }

    [Fact]
    public void Unbalanced_entry_is_rejected()
    {
        var entry = JournalEntry.Create(new DateOnly(2026, 10, 1), "Invalid entry");
        entry.AddLine("111", new Money(100_000m, "VND"), Money.Zero());
        entry.AddLine("411", Money.Zero(), new Money(90_000m, "VND"));

        Assert.Throws<InvalidOperationException>(() => entry.ValidateBalanced());
    }
}
