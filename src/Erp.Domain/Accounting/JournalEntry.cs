using NewDotnetErp.Domain.Common;

namespace NewDotnetErp.Domain.Accounting;

public sealed class JournalEntry : AggregateRoot
{
    private readonly List<JournalLine> _lines = [];

    public JournalEntryStatus Status { get; private set; }
    public Guid? ReversesEntryId { get; private set; }

    public DateOnly PostingDate { get; private set; }
    public string Description { get; private set; }
    public IReadOnlyCollection<JournalLine> Lines => _lines.AsReadOnly();

    private JournalEntry(DateOnly postingDate, string description)
    {
        PostingDate = postingDate;
        Description = description;
    }

    public static JournalEntry Create(DateOnly postingDate, string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.", nameof(description));

        return new JournalEntry(postingDate, description.Trim());
    }

    public void AddLine(string accountCode, Money debit, Money credit)
    {
        if (Status != JournalEntryStatus.Draft)
            throw new InvalidOperationException("Only draft journal entries can be edited.");

        if (string.IsNullOrWhiteSpace(debit.Currency))
            throw new ArgumentException("Debit currency is required.", nameof(debit));
        if (string.IsNullOrWhiteSpace(credit.Currency))
            throw new ArgumentException("Credit currency is required.", nameof(credit));

        if (!string.Equals(debit.Currency, credit.Currency, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Debit and credit must use the same currency.");

        if (_lines.Count > 0 && !string.Equals(_lines[0].Debit.Currency, debit.Currency, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("A journal entry cannot mix currencies.");

        if (string.IsNullOrWhiteSpace(accountCode))
            throw new ArgumentException("Account code is required.", nameof(accountCode));

        if (debit.Amount < 0)
            throw new ArgumentOutOfRangeException(nameof(debit), "Debit cannot be negative.");
        if (credit.Amount < 0)
            throw new ArgumentOutOfRangeException(nameof(credit), "Credit cannot be negative.");

        if (debit.Amount > 0 && credit.Amount > 0)
            throw new InvalidOperationException("A journal line cannot contain both debit and credit.");

        if (debit.Amount == 0 && credit.Amount == 0)
            throw new InvalidOperationException("A journal line must contain a debit or credit amount.");

        _lines.Add(new JournalLine(accountCode.Trim(), debit, credit));
    }

    public void Post()
    {
        if (Status != JournalEntryStatus.Draft)
            throw new InvalidOperationException("Only draft journal entries can be posted.");

        ValidateBalanced();
        Status = JournalEntryStatus.Posted;
        Raise(new JournalEntryPosted(Id, PostingDate));
    }

    public JournalEntry Reverse(DateOnly reversalDate, string description)
    {
        if (Status != JournalEntryStatus.Posted)
            throw new InvalidOperationException("Only posted journal entries can be reversed.");

        var reversal = Create(reversalDate, description);
        reversal.ReversesEntryId = Id;
        foreach (var line in _lines)
            reversal.AddLine(line.AccountCode, line.Credit, line.Debit);
        reversal.Post();

        Status = JournalEntryStatus.Reversed;
        Raise(new JournalEntryReversed(Id, reversal.Id, reversalDate));
        return reversal;
    }

    public void ValidateBalanced()
    {
        if (_lines.Count < 2)
            throw new InvalidOperationException("A journal entry must contain at least two lines.");

        var currencies = _lines
            .SelectMany(x => new[] { x.Debit.Currency, x.Credit.Currency })
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (currencies.Count > 1)
            throw new InvalidOperationException("A journal entry cannot mix currencies in this first core model.");

        var debit = _lines.Sum(x => x.Debit.Amount);
        var credit = _lines.Sum(x => x.Credit.Amount);

        if (debit != credit)
            throw new InvalidOperationException("Journal entry is not balanced.");
    }
}

public sealed record JournalLine(string AccountCode, Money Debit, Money Credit);

public enum JournalEntryStatus
{
    Draft = 0,
    Posted = 1,
    Reversed = 2
}

public sealed record JournalEntryPosted(Guid EntryId, DateOnly PostingDate);
public sealed record JournalEntryReversed(Guid EntryId, Guid ReversalEntryId, DateOnly ReversalDate);
