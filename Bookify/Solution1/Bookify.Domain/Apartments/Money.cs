namespace Bookify.Domain.Apartments;

public sealed record Money(decimal Amount, Currency currency)
{
    public static Money operator + (Money a, Money b)
    {
        if (a.currency != b.currency)
        {
            throw new InvalidOperationException("Cannot add Money with different currencies.");
        }

        return new Money(a.Amount + b.Amount, a.currency);
    }

    public static Money Zero() => new Money(0, Currency.None);
}