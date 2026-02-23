using BarcodeTracking.Application.Common;
using BarcodeTracking.Application.DTOs;
using MediatR;

namespace BarcodeTracking.Application.Products.Queries.GetAllProducts;

public record GetAllProductsQuery : IRequest<Result<IReadOnlyList<ProductResponse>>>;
