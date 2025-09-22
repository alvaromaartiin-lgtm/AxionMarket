namespace AxionMarket.Domain.ValueObjects;

public readonly struct Money
{
    public decimal Value { get; }

    public Money(decimal value)
    {
        Value = decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    }

    public static implicit operator decimal(Money money) => money.Value;

    public static Money From(decimal value) => new(value);

    public Money Add(decimal other) => new(Value + other);

    public Money Subtract(decimal other) => new(Value - other);

    public Money Multiply(decimal factor) => new(Value * factor);

    public override string ToString() => Value.ToString("0.00");
}
