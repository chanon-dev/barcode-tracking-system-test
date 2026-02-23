using BarcodeTracking.Application.Common;
using BarcodeTracking.Application.DTOs;
using BarcodeTracking.Domain.Entities;
using BarcodeTracking.Domain.Interfaces;
using BarcodeTracking.Domain.ValueObjects;
using MediatR;

namespace BarcodeTracking.Application.Products.Commands.CreateProduct;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, Result<ProductResponse>>
{
    private readonly IProductRepository _repo;

    public CreateProductHandler(IProductRepository repo) => _repo = repo;

    public async Task<Result<ProductResponse>> Handle(
        CreateProductCommand request, CancellationToken cancellationToken)
    {
        ProductCode code;
        try
        {
            code = ProductCode.Create(request.ProductCode);
        }
        catch (ArgumentException ex)
        {
            return Result<ProductResponse>.Failure(ex.Message);
        }

        if (await _repo.ExistsByCodeAsync(code.Value, cancellationToken))
            return Result<ProductResponse>.Failure($"Product code '{code.Value}' already exists.");

        var product = Product.Create(code);
        var created = await _repo.AddAsync(product, cancellationToken);

        return Result<ProductResponse>.Success(new ProductResponse(created.Id, created.ProductCode, created.CreatedAt));
    }
}
