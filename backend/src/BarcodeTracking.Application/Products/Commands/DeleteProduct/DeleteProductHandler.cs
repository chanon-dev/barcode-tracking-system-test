using BarcodeTracking.Application.Common;
using BarcodeTracking.Domain.Interfaces;
using MediatR;

namespace BarcodeTracking.Application.Products.Commands.DeleteProduct;

public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, Result<bool>>
{
    private readonly IProductRepository _repo;

    public DeleteProductHandler(IProductRepository repo) => _repo = repo;

    public async Task<Result<bool>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _repo.GetByIdAsync(request.Id, cancellationToken);
        if (product is null)
            return Result<bool>.Failure($"Product with id {request.Id} not found.");

        await _repo.DeleteAsync(product, cancellationToken);
        return Result<bool>.Success(true);
    }
}
