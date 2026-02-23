using System.Net;
using System.Net.Http.Json;
using BarcodeTracking.Application.DTOs;
using BarcodeTracking.Application.Products.Commands.CreateProduct;
using BarcodeTracking.Application.Products.Commands.DeleteProduct;
using BarcodeTracking.Application.Products.Queries.GetAllProducts;
using BarcodeTracking.Application.Common;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace BarcodeTracking.API.Tests.Controllers;

public class ProductsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly Mock<IMediator> _mediatorMock = new();

    public ProductsControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove existing IMediator and replace with mock
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IMediator));
                if (descriptor != null) services.Remove(descriptor);
                services.AddSingleton(_mediatorMock.Object);
            });
        });
    }

    [Fact]
    public async Task GetAll_Returns200WithList()
    {
        var products = new List<ProductResponse>
        {
            new(1, "A1B2-C3D4-E5F6-G7H8", DateTime.UtcNow)
        };
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetAllProductsQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<ProductResponse>>.Success(products));

        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/products");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<List<ProductResponse>>();
        body.Should().HaveCount(1);
    }

    [Fact]
    public async Task Create_ValidCode_Returns201()
    {
        var product = new ProductResponse(1, "A1B2-C3D4-E5F6-G7H8", DateTime.UtcNow);
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<CreateProductCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<ProductResponse>.Success(product));

        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/products", new CreateProductRequest("A1B2-C3D4-E5F6-G7H8"));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Create_DuplicateCode_Returns409()
    {
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<CreateProductCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<ProductResponse>.Failure("already exists"));

        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/products", new CreateProductRequest("A1B2-C3D4-E5F6-G7H8"));

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Delete_ExistingId_Returns204()
    {
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<DeleteProductCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        var client = _factory.CreateClient();
        var response = await client.DeleteAsync("/api/products/1");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Delete_NonExistingId_Returns404()
    {
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<DeleteProductCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("not found"));

        var client = _factory.CreateClient();
        var response = await client.DeleteAsync("/api/products/99");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_InvalidJsonBody_Returns400()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsync(
            "/api/products",
            new StringContent("not-valid-json", System.Text.Encoding.UTF8, "application/json"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
