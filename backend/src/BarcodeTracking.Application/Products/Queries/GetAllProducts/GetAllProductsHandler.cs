using BarcodeTracking.Application.Common;
using BarcodeTracking.Application.DTOs;
using BarcodeTracking.Domain.Interfaces;
using MediatR;

namespace BarcodeTracking.Application.Products.Queries.GetAllProducts;

public class GetAllProductsHandler : IRequestHandler<GetAllProductsQuery, Result<IReadOnlyList<ProductResponse>>>
{
    private readonly IProductRepository _repo;

    public GetAllProductsHandler(IProductRepository repo) => _repo = repo;

    public async Task<Result<IReadOnlyList<ProductResponse>>> Handle(
        GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _repo.GetAllAsync(cancellationToken);
        var response = products
            .Select(p => new ProductResponse(p.Id, p.ProductCode, p.CreatedAt))
            .ToList()
            .AsReadOnly();

        return Result<IReadOnlyList<ProductResponse>>.Success(response);
    }
}
