using BarcodeTracking.Application.Products.Commands.DeleteProduct;
using BarcodeTracking.Domain.Entities;
using BarcodeTracking.Domain.Interfaces;
using BarcodeTracking.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace BarcodeTracking.Application.Tests.Products.Commands;

public class DeleteProductHandlerTests
{
    private readonly Mock<IProductRepository> _repoMock = new();
    private readonly DeleteProductHandler _handler;

    public DeleteProductHandlerTests()
    {
        _handler = new DeleteProductHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingId_ReturnsSuccess()
    {
        var product = Product.Create(ProductCode.Create("A1B2-C3D4-E5F6-G7H8"));
        _repoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(product);

        var result = await _handler.Handle(new DeleteProductCommand(1), default);

        result.IsSuccess.Should().BeTrue();
        _repoMock.Verify(r => r.DeleteAsync(product, default), Times.Once);
    }

    [Fact]
    public async Task Handle_NonExistingId_ReturnsFailure()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((Product?)null);

        var result = await _handler.Handle(new DeleteProductCommand(99), default);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("not found");
        _repoMock.Verify(r => r.DeleteAsync(It.IsAny<Product>(), default), Times.Never);
    }
}
