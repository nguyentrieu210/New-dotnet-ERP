using NewDotnetErp.Domain.Accounting;

namespace NewDotnetErp.Domain.Tests.Accounting;

public sealed class JournalEntryTests
{
    [Fact]
    public void BalancedEntryIsAccepted()
    {
        var entry = JournalEntry.Create(new DateOnly(2026, 10, 1), "Opening capital");
        entry.AddLine("111", new Money(100_000m, "VND"), Money.Zero());
        entry.AddLine("411", Money.Zero(), new Money(100_000m, "VND"));

        entry.ValidateBalanced();
    }

    [Fact]
    public void UnbalancedEntryIsRejected()
    {
        var entry = JournalEntry.Create(new DateOnly(2026, 10, 1), "Invalid entry");
        entry.AddLine("111", new Money(100_000m, "VND"), Money.Zero());
        entry.AddLine("411", Money.Zero(), new Money(90_000m, "VND"));

        Assert.Throws<InvalidOperationException>(() => entry.ValidateBalanced());
    }
}
