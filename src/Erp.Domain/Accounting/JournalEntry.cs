using NewDotnetErp.Domain.Common;

namespace NewDotnetErp.Domain.Accounting;

public sealed class JournalEntry : Entity
{
    private readonly List<JournalLine> _lines = [];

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
        if (string.IsNullOrWhiteSpace(accountCode))
            throw new ArgumentException("Account code is required.", nameof(accountCode));

        if (debit.Amount < 0 || credit.Amount < 0)
            throw new ArgumentOutOfRangeException(nameof(debit), "Debit and credit cannot be negative.");

        if (debit.Amount > 0 && credit.Amount > 0)
            throw new InvalidOperationException("A journal line cannot contain both debit and credit.");

        if (debit.Amount == 0 && credit.Amount == 0)
            throw new InvalidOperationException("A journal line must contain a debit or credit amount.");

        _lines.Add(new JournalLine(accountCode.Trim(), debit, credit));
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
