using BarcodeTracking.Application.Common;
using BarcodeTracking.Application.DTOs;
using MediatR;

namespace BarcodeTracking.Application.Products.Commands.CreateProduct;

public record CreateProductCommand(string ProductCode) : IRequest<Result<ProductResponse>>;
