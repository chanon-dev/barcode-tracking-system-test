using System.Text.RegularExpressions;

namespace BarcodeTracking.Domain.ValueObjects;

public sealed class ProductCode : IEquatable<ProductCode>
{
    private static readonly Regex _pattern = new(@"^[A-Z0-9]{4}-[A-Z0-9]{4}-[A-Z0-9]{4}-[A-Z0-9]{4}$", RegexOptions.Compiled);

    public string Value { get; }

    private ProductCode(string value) => Value = value;

    public static ProductCode Create(string raw)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(raw);

        var normalized = raw.Trim().ToUpperInvariant();

        if (!_pattern.IsMatch(normalized))
            throw new ArgumentException($"Invalid product code format: '{raw}'. Expected XXXX-XXXX-XXXX-XXXX (A-Z, 0-9).");

        return new ProductCode(normalized);
    }

    /// <summary>Returns the 16-character code without dashes.</summary>
    public string ToRawCode() => Value.Replace("-", string.Empty);

    public bool Equals(ProductCode? other) => other is not null && Value == other.Value;
    public override bool Equals(object? obj) => obj is ProductCode pc && Equals(pc);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value;
}
