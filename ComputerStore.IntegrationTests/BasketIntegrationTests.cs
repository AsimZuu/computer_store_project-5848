using System.Net.Http.Json;
using ComputerStore.Application.DTOs.Basket;
using Xunit;

namespace ComputerStore.IntegrationTests;

public class BasketIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public BasketIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CalculateBasket_EndToEnd_AppliesDiscountsCorrectly()
    {
        // Because our Factory intercepts the database and provides IDs 1 and 2, 
        // we can just directly fire the HTTP request!
        var basketRequest = new BasketRequestDto
        {
            Items = new List<BasketItemRequestDto>
            {
                new BasketItemRequestDto { ProductId = 1, Quantity = 2 }, // 2x CPUs
                new BasketItemRequestDto { ProductId = 2, Quantity = 1 }  // 1x Keyboard
            }
        };

        // Hit the real API endpoint
        var calculateResponse = await _client.PostAsJsonAsync("/api/Basket/calculate", basketRequest);
        calculateResponse.EnsureSuccessStatusCode();

        var result = await calculateResponse.Content.ReadFromJsonAsync<BasketResultDto>();

        Assert.NotNull(result);
        Assert.Equal(1041.97, result.OriginalTotal);
        Assert.Equal(23.80, result.DiscountApplied);
        Assert.Equal(1018.17, result.FinalTotal);
    }
}
