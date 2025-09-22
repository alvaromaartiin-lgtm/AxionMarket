namespace AxionMarket.Domain.ValueObjects;

public readonly struct DocumentNumber
{
    public string Value { get; }

    public DocumentNumber(string value)
    {
        Value = value;
    }

    public override string ToString() => Value;
    public static implicit operator string(DocumentNumber number) => number.Value;
}
