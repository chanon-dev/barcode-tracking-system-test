using BarcodeTracking.Application.Products.Queries.GetAllProducts;
using BarcodeTracking.Domain.Entities;
using BarcodeTracking.Domain.Interfaces;
using BarcodeTracking.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace BarcodeTracking.Application.Tests.Products.Queries;

public class GetAllProductsHandlerTests
{
    private readonly Mock<IProductRepository> _repoMock = new();
    private readonly GetAllProductsHandler _handler;

    public GetAllProductsHandlerTests()
    {
        _handler = new GetAllProductsHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_WithProducts_ReturnsMappedList()
    {
        var products = new List<Product>
        {
            Product.Create(ProductCode.Create("A1B2-C3D4-E5F6-G7H8")),
            Product.Create(ProductCode.Create("0000-1111-2222-3333"))
        };
        _repoMock.Setup(r => r.GetAllAsync(default)).ReturnsAsync(products);

        var result = await _handler.Handle(new GetAllProductsQuery(), default);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value![0].ProductCode.Should().Be("A1B2-C3D4-E5F6-G7H8");
    }

    [Fact]
    public async Task Handle_EmptyRepository_ReturnsEmptyList()
    {
        _repoMock.Setup(r => r.GetAllAsync(default)).ReturnsAsync(new List<Product>());

        var result = await _handler.Handle(new GetAllProductsQuery(), default);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEmpty();
    }
}
