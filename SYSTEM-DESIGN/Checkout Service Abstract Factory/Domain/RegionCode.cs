public readonly record struct RegionCode
{
    public string Value { get; }
    public RegionCode(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value.Trim().ToUpperInvariant();
    }
    public override string ToString() => Value;
}