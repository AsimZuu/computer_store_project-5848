using ComputerStore.Application.DTOs.Basket;
using ComputerStore.Application.Interfaces;
using ComputerStore.Application.Services.Interfaces;

namespace ComputerStore.Application.Services.Implementations;

public class BasketService : IBasketService
{
    private readonly IProductRepository _productRepository;

    public BasketService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<BasketResultDto> CalculateBasketAsync(BasketRequestDto request)
    {
        double originalTotal = 0;
        double discountApplied = 0;
        
        var categoryCounts = new Dictionary<int, int>();
        var basketItems = new List<(Domain.Entities.Product Product, int Quantity)>();

        // 1. Load products & evaluate Rule 4 (Stock limits)
        foreach (var item in request.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);
            
            if (product == null)
                throw new InvalidOperationException($"Product with ID {item.ProductId} not found.");

            // RULE 4: Meaningful error for invalid cart
            if (item.Quantity > product.Quantity)
                throw new InvalidOperationException($"Not enough stock for '{product.Name}'. Requested: {item.Quantity}, Available: {product.Quantity}");

            basketItems.Add((product, item.Quantity));
            originalTotal += product.Price * item.Quantity;

            // Tally categories to prepare for Rule 2
            foreach (var category in product.Categories)
            {
                if (!categoryCounts.ContainsKey(category.Id))
                    categoryCounts[category.Id] = 0;
                
                categoryCounts[category.Id] += item.Quantity;
            }
        }

        // RULE 1: When purchasing a single product, no discount is applied.
        int totalItemsInBasket = request.Items.Sum(i => i.Quantity);
        
        if (totalItemsInBasket > 1)
        {
            foreach (var item in basketItems)
            {
                bool qualifiesForDiscount = false;
                
                // RULE 2: More than one product of the same category gets 5%
                foreach (var category in item.Product.Categories)
                {
                    if (categoryCounts.ContainsKey(category.Id) && categoryCounts[category.Id] > 1)
                    {
                        qualifiesForDiscount = true;
                        break;
                    }
                }

                if (qualifiesForDiscount)
                {
                    // RULE 3: ONLY the first copy of the product has the right to the reduction
                    discountApplied += item.Product.Price * 0.05;
                }
            }
        }

        return new BasketResultDto
        {
            OriginalTotal = Math.Round(originalTotal, 2),
            DiscountApplied = Math.Round(discountApplied, 2),
            FinalTotal = Math.Round(originalTotal - discountApplied, 2),
            DiscountMessage = discountApplied > 0 ? "Category discounts applied successfully." : "No discounts applied."
        };
    }
}
