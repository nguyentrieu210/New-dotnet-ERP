namespace NewDotnetErp.Domain.Accounting;

public readonly record struct Money(decimal Amount, string Currency)
{
    public static Money Zero(string currency = "VND") => new(0m, currency);

    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);
        return new(Amount - other.Amount, Currency);
    }

    private void EnsureSameCurrency(Money other)
    {
        if (!string.Equals(Currency, other.Currency, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Money currency mismatch.");
    }
}
