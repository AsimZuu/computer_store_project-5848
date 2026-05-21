using ComputerStore.Api.Controllers;
using ComputerStore.Application.DTOs.Product;
using ComputerStore.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ComputerStore.Tests.Controllers;

public class ProductsControllerTests
{
    private readonly Mock<IProductService> _mockProductService;
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _mockProductService = new Mock<IProductService>();
        _controller = new ProductsController(_mockProductService.Object);
    }

    [Fact]
    public async Task GetProducts_ReturnsOkObjectResult_WithListOfProducts()
    {
        // Arrange
        var mockProducts = new List<ProductDto>
        {
            new ProductDto { Id = 1, Name = "Laptop", Price = 999.99, Quantity = 5 },
            new ProductDto { Id = 2, Name = "Mouse", Price = 49.99, Quantity = 20 }
        };
        _mockProductService.Setup(s => s.GetAllProductsAsync()).ReturnsAsync(mockProducts);

        // Act
        var result = await _controller.GetProducts();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnProducts = Assert.IsType<List<ProductDto>>(okResult.Value);
        Assert.Equal(2, returnProducts.Count);
    }

    [Fact]
    public async Task GetProduct_ReturnsNotFound_WhenProductDoesNotExist()
    {
        // Arrange
        _mockProductService.Setup(s => s.GetProductByIdAsync(99)).ReturnsAsync((ProductDto?)null);

        // Act
        var result = await _controller.GetProduct(99);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task CreateProduct_ReturnsCreatedAtActionResult_WhenValid()
    {
        // Arrange
        var createDto = new CreateProductDto { Name = "Keyboard", Price = 100, Quantity = 10, CategoryIds = new List<int> { 1 } };
        var createdProduct = new ProductDto { Id = 3, Name = "Keyboard", Price = 100, Quantity = 10 };
        
        _mockProductService.Setup(s => s.CreateProductAsync(createDto)).ReturnsAsync(createdProduct);

        // Act
        var result = await _controller.CreateProduct(createDto);

        // Assert
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal("GetProduct", createdAtActionResult.ActionName);
        
        var returnValue = Assert.IsType<ProductDto>(createdAtActionResult.Value);
        Assert.Equal(3, returnValue.Id);
    }
}
