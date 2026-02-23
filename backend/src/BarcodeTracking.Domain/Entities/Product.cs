using BarcodeTracking.Domain.ValueObjects;

namespace BarcodeTracking.Domain.Entities;

public class Product
{
    public int Id { get; private set; }
    public string ProductCode { get; private set; } = default!;
    public DateTime CreatedAt { get; private set; }

    // EF Core constructor
    private Product() { }

    public static Product Create(ProductCode code)
    {
        return new Product
        {
            ProductCode = code.Value,
            CreatedAt = DateTime.UtcNow
        };
    }
}
