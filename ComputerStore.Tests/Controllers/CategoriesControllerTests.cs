using ComputerStore.Api.Controllers;
using ComputerStore.Application.DTOs.Category;
using ComputerStore.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ComputerStore.Tests.Controllers;

public class CategoriesControllerTests
{
    private readonly Mock<ICategoryService> _mockCategoryService;
    private readonly CategoriesController _controller;

    public CategoriesControllerTests()
    {
        _mockCategoryService = new Mock<ICategoryService>();
        _controller = new CategoriesController(_mockCategoryService.Object);
    }

    [Fact]
    public async Task GetCategories_ReturnsOkResult_WithData()
    {
        // Arrange
        var mockCategories = new List<CategoryDto>
        {
            new CategoryDto { Id = 1, Name = "Electronics" }
        };
        _mockCategoryService.Setup(s => s.GetAllCategoriesAsync()).ReturnsAsync(mockCategories);

        // Act
        var result = await _controller.GetCategories();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnCategories = Assert.IsType<List<CategoryDto>>(okResult.Value);
        Assert.Single(returnCategories);
    }
}
