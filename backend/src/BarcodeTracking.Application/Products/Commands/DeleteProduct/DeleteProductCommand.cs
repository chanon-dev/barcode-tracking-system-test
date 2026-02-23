using BarcodeTracking.Application.Common;
using MediatR;

namespace BarcodeTracking.Application.Products.Commands.DeleteProduct;

public record DeleteProductCommand(int Id) : IRequest<Result<bool>>;
