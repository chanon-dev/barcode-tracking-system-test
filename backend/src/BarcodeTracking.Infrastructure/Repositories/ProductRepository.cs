using BarcodeTracking.Domain.Entities;
using BarcodeTracking.Domain.Interfaces;
using BarcodeTracking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BarcodeTracking.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _db;

    public ProductRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
        => await _db.Products.OrderBy(p => p.Id).ToListAsync(ct);

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _db.Products.FindAsync([id], ct);

    public async Task<bool> ExistsByCodeAsync(string productCode, CancellationToken ct = default)
        => await _db.Products.AnyAsync(p => p.ProductCode == productCode, ct);

    public async Task<Product> AddAsync(Product product, CancellationToken ct = default)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync(ct);
        return product;
    }

    public async Task DeleteAsync(Product product, CancellationToken ct = default)
    {
        _db.Products.Remove(product);
        await _db.SaveChangesAsync(ct);
    }
}
