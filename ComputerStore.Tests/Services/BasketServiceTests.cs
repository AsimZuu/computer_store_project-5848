using ComputerStore.Application.DTOs.Basket;
using ComputerStore.Application.Interfaces;
using ComputerStore.Application.Services.Implementations;
using ComputerStore.Domain.Entities;
using Moq;
using Xunit;

namespace ComputerStore.Tests.Services;

public class BasketServiceTests
{
    private readonly Mock<IProductRepository> _mockRepo;
    private readonly BasketService _basketService;

    public BasketServiceTests()
    {
        _mockRepo = new Mock<IProductRepository>();
        _basketService = new BasketService(_mockRepo.Object);
    }

    private Product CreateMockProduct(int id, string name, double price, int quantity, Category category)
    {
        return new Product
        {
            Id = id,
            Name = name,
            Price = price,
            Quantity = quantity,
            Categories = new List<Category> { category }
        };
    }

    [Fact]
    public async Task CalculateBasket_Rule1_SingleProduct_NoDiscount()
    {
        // Arrange
        var cat = new Category { Id = 1, Name = "Mouse" };
        var product = CreateMockProduct(1, "Logitech Mouse", 50.0, 10, cat);
        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(product);

        var request = new BasketRequestDto
        {
            Items = new List<BasketItemRequestDto> { new BasketItemRequestDto { ProductId = 1, Quantity = 1 } }
        };

        // Act
        var result = await _basketService.CalculateBasketAsync(request);

        // Assert
        Assert.Equal(50.0, result.OriginalTotal);
        Assert.Equal(0, result.DiscountApplied);
        Assert.Equal(50.0, result.FinalTotal);
        Assert.Equal("No discounts applied.", result.DiscountMessage);
    }

    [Fact]
    public async Task CalculateBasket_Rules2And3_ExampleScenario_OnlyFirstCopyDiscounted()
    {
        // Arrange: 2x Intel CPUs (Id:1), 1x Keyboard (Id:2)
        var cpuCat = new Category { Id = 1, Name = "CPU" };
        var keyCat = new Category { Id = 2, Name = "Keyboard" };

        var cpu = CreateMockProduct(1, "Intel's Core i9-9900K", 475.99, 10, cpuCat);
        var keyboard = CreateMockProduct(2, "Razer BlackWidow Keyboard", 89.99, 10, keyCat);

        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(cpu);
        _mockRepo.Setup(repo => repo.GetByIdAsync(2)).ReturnsAsync(keyboard);

        var request = new BasketRequestDto
        {
            Items = new List<BasketItemRequestDto>
            {
                new BasketItemRequestDto { ProductId = 1, Quantity = 2 }, // 2 CPUs (Qualifies for Rule 2)
                new BasketItemRequestDto { ProductId = 2, Quantity = 1 }  // 1 Keyboard
            }
        };

        // Act
        var result = await _basketService.CalculateBasketAsync(request);

        // Assert
        double expectedOriginalTotal = (475.99 * 2) + 89.99; // 1041.97
        double expectedDiscount = 475.99 * 0.05; // Rule 3: Only the FIRST copy of the CPU gets 5% = 23.80 (Math.Round handles rounding)
        
        Assert.Equal(Math.Round(expectedOriginalTotal, 2), result.OriginalTotal);
        Assert.Equal(Math.Round(expectedDiscount, 2), result.DiscountApplied);
        Assert.Equal(Math.Round(expectedOriginalTotal - expectedDiscount, 2), result.FinalTotal);
    }

    [Fact]
    public async Task CalculateBasket_Rule2_MultipleDifferentProductsInSameCategory_DiscountAppliedToFirstCopyOfEach()
    {
        // Arrange: Two DIFFERENT products, but they share the same Category
        var ramCat = new Category { Id = 1, Name = "RAM" };

        var ram1 = CreateMockProduct(1, "Kingston 8GB", 40.0, 10, ramCat);
        var ram2 = CreateMockProduct(2, "Corsair 8GB", 60.0, 10, ramCat);

        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(ram1);
        _mockRepo.Setup(repo => repo.GetByIdAsync(2)).ReturnsAsync(ram2);

        var request = new BasketRequestDto
        {
            Items = new List<BasketItemRequestDto>
            {
                new BasketItemRequestDto { ProductId = 1, Quantity = 1 },
                new BasketItemRequestDto { ProductId = 2, Quantity = 1 }
            }
        };

        // Act
        var result = await _basketService.CalculateBasketAsync(request);

        // Assert
        // Total RAM items = 2, so the category "RAM" qualifies for Rule 2.
        // Both items get 5% off their respective first copies.
        double expectedDiscount = (40.0 * 0.05) + (60.0 * 0.05); // 2.0 + 3.0 = 5.0

        Assert.Equal(100.0, result.OriginalTotal);
        Assert.Equal(5.0, result.DiscountApplied);
        Assert.Equal(95.0, result.FinalTotal);
    }

    [Fact]
    public async Task CalculateBasket_Rule4_NotEnoughStock_ThrowsException()
    {
        // Arrange: Stock is only 2
        var cat = new Category { Id = 1, Name = "GPU" };
        var gpu = CreateMockProduct(1, "Nvidia RTX 4090", 1500.0, 2, cat);
        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(gpu);

        var request = new BasketRequestDto
        {
            Items = new List<BasketItemRequestDto> { new BasketItemRequestDto { ProductId = 1, Quantity = 5 } } // Wants 5
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _basketService.CalculateBasketAsync(request));
        
        Assert.Contains("Not enough stock", exception.Message);
        Assert.Contains("Available: 2", exception.Message);
        Assert.Contains("Requested: 5", exception.Message);
    }
}
