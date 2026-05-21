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

    private Product CreateMockProduct(int id, string name, double price, int quantity, List<Category> categories)
    {
        return new Product
        {
            Id = id,
            Name = name,
            Price = price,
            Quantity = quantity,
            Categories = categories
        };
    }

    // --- ORIGINAL TESTS ---

    [Fact]
    public async Task CalculateBasket_Rule1_SingleProduct_NoDiscount()
    {
        var cat = new Category { Id = 1, Name = "Mouse" };
        var product = CreateMockProduct(1, "Logitech Mouse", 50.0, 10, new List<Category> { cat });
        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(product);

        var request = new BasketRequestDto { Items = new List<BasketItemRequestDto> { new BasketItemRequestDto { ProductId = 1, Quantity = 1 } } };
        var result = await _basketService.CalculateBasketAsync(request);

        Assert.Equal(0, result.DiscountApplied);
    }

    [Fact]
    public async Task CalculateBasket_Rules2And3_ExampleScenario_OnlyFirstCopyDiscounted()
    {
        var cpuCat = new Category { Id = 1, Name = "CPU" };
        var keyCat = new Category { Id = 2, Name = "Keyboard" };

        var cpu = CreateMockProduct(1, "Intel Core i9", 475.99, 10, new List<Category> { cpuCat });
        var keyboard = CreateMockProduct(2, "Razer Keyboard", 89.99, 10, new List<Category> { keyCat });

        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(cpu);
        _mockRepo.Setup(repo => repo.GetByIdAsync(2)).ReturnsAsync(keyboard);

        var request = new BasketRequestDto { Items = new List<BasketItemRequestDto> { 
            new BasketItemRequestDto { ProductId = 1, Quantity = 2 }, 
            new BasketItemRequestDto { ProductId = 2, Quantity = 1 } 
        }};

        var result = await _basketService.CalculateBasketAsync(request);
        Assert.Equal(Math.Round(475.99 * 0.05, 2), result.DiscountApplied);
    }

    [Fact]
    public async Task CalculateBasket_Rule2_MultipleDifferentProductsInSameCategory_DiscountAppliedToFirstCopyOfEach()
    {
        var ramCat = new Category { Id = 1, Name = "RAM" };
        var ram1 = CreateMockProduct(1, "Kingston 8GB", 40.0, 10, new List<Category> { ramCat });
        var ram2 = CreateMockProduct(2, "Corsair 8GB", 60.0, 10, new List<Category> { ramCat });

        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(ram1);
        _mockRepo.Setup(repo => repo.GetByIdAsync(2)).ReturnsAsync(ram2);

        var request = new BasketRequestDto { Items = new List<BasketItemRequestDto> { 
            new BasketItemRequestDto { ProductId = 1, Quantity = 1 }, 
            new BasketItemRequestDto { ProductId = 2, Quantity = 1 } 
        }};

        var result = await _basketService.CalculateBasketAsync(request);
        Assert.Equal(5.0, result.DiscountApplied);
    }

    [Fact]
    public async Task CalculateBasket_Rule4_NotEnoughStock_ThrowsException()
    {
        var cat = new Category { Id = 1, Name = "GPU" };
        var gpu = CreateMockProduct(1, "RTX 4090", 1500.0, 2, new List<Category> { cat });
        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(gpu);

        var request = new BasketRequestDto { Items = new List<BasketItemRequestDto> { new BasketItemRequestDto { ProductId = 1, Quantity = 5 } } };
        await Assert.ThrowsAsync<InvalidOperationException>(() => _basketService.CalculateBasketAsync(request));
    }

    // --- NEW ADVANCED EDGE CASES ---

    [Fact]
    public async Task CalculateBasket_MultipleItemsButNoSharedCategories_NoDiscount()
    {
        var cat1 = new Category { Id = 1, Name = "CPU" };
        var cat2 = new Category { Id = 2, Name = "Mouse" };
        var cat3 = new Category { Id = 3, Name = "Monitor" };

        var prod1 = CreateMockProduct(1, "CPU", 100, 10, new List<Category> { cat1 });
        var prod2 = CreateMockProduct(2, "Mouse", 50, 10, new List<Category> { cat2 });
        var prod3 = CreateMockProduct(3, "Monitor", 200, 10, new List<Category> { cat3 });

        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(prod1);
        _mockRepo.Setup(repo => repo.GetByIdAsync(2)).ReturnsAsync(prod2);
        _mockRepo.Setup(repo => repo.GetByIdAsync(3)).ReturnsAsync(prod3);

        var request = new BasketRequestDto { Items = new List<BasketItemRequestDto> { 
            new BasketItemRequestDto { ProductId = 1, Quantity = 1 }, 
            new BasketItemRequestDto { ProductId = 2, Quantity = 1 },
            new BasketItemRequestDto { ProductId = 3, Quantity = 1 }
        }};

        var result = await _basketService.CalculateBasketAsync(request);
        Assert.Equal(0, result.DiscountApplied);
    }

    [Fact]
    public async Task CalculateBasket_ProductWithOverlappingCategories_DiscountAppliedOnlyOnce()
    {
        var catKeyboard = new Category { Id = 1, Name = "Keyboard" };
        var catPeriphery = new Category { Id = 2, Name = "Periphery" };

        // Product 1 has BOTH categories
        var razer = CreateMockProduct(1, "Razer Keyboard", 100, 10, new List<Category> { catKeyboard, catPeriphery });
        
        // Product 2 only has Periphery (Triggering Rule 2 for the Periphery category)
        var mousepad = CreateMockProduct(2, "Mousepad", 20, 10, new List<Category> { catPeriphery });

        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(razer);
        _mockRepo.Setup(repo => repo.GetByIdAsync(2)).ReturnsAsync(mousepad);

        var request = new BasketRequestDto { Items = new List<BasketItemRequestDto> { 
            new BasketItemRequestDto { ProductId = 1, Quantity = 1 }, 
            new BasketItemRequestDto { ProductId = 2, Quantity = 1 }
        }};

        var result = await _basketService.CalculateBasketAsync(request);

        // Razer gets 5% off ($5). Mousepad gets 5% off ($1).
        // Crucially, Razer shouldn't get 10% off just because it belongs to two categories.
        Assert.Equal(6.0, result.DiscountApplied);
    }

    [Fact]
    public async Task CalculateBasket_ProductDoesNotExist_ThrowsException()
    {
        // Setup the repo to return null (product not found)
        _mockRepo.Setup(repo => repo.GetByIdAsync(99)).ReturnsAsync((Product?)null);

        var request = new BasketRequestDto { Items = new List<BasketItemRequestDto> { new BasketItemRequestDto { ProductId = 99, Quantity = 1 } } };
        
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _basketService.CalculateBasketAsync(request));
        Assert.Contains("Product with ID 99 not found", exception.Message);
    }
}
