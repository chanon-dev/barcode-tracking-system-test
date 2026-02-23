using BarcodeTracking.Application.Products.Commands.CreateProduct;
using BarcodeTracking.Domain.Entities;
using BarcodeTracking.Domain.Interfaces;
using BarcodeTracking.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace BarcodeTracking.Application.Tests.Products.Commands;

public class CreateProductHandlerTests
{
    private readonly Mock<IProductRepository> _repoMock = new();
    private readonly CreateProductHandler _handler;

    public CreateProductHandlerTests()
    {
        _handler = new CreateProductHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ValidNewCode_ReturnsSuccess()
    {
        const string code = "A1B2-C3D4-E5F6-G7H8";
        _repoMock.Setup(r => r.ExistsByCodeAsync(code, default)).ReturnsAsync(false);
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Product>(), default))
            .ReturnsAsync((Product p, CancellationToken _) => p);

        var result = await _handler.Handle(new CreateProductCommand(code), default);

        result.IsSuccess.Should().BeTrue();
        result.Value!.ProductCode.Should().Be(code);
    }

    [Fact]
    public async Task Handle_DuplicateCode_ReturnsFailure()
    {
        const string code = "A1B2-C3D4-E5F6-G7H8";
        _repoMock.Setup(r => r.ExistsByCodeAsync(code, default)).ReturnsAsync(true);

        var result = await _handler.Handle(new CreateProductCommand(code), default);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("already exists");
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Product>(), default), Times.Never);
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("A1B2C3D4E5F6G7H8")]
    [InlineData("")]
    public async Task Handle_InvalidFormat_ReturnsFailure(string code)
    {
        var result = await _handler.Handle(new CreateProductCommand(code), default);

        result.IsSuccess.Should().BeFalse();
        _repoMock.Verify(r => r.ExistsByCodeAsync(It.IsAny<string>(), default), Times.Never);
    }
}
