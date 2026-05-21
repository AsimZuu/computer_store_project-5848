using ComputerStore.Application.DTOs.Product;
using ComputerStore.Application.Interfaces;
using ComputerStore.Domain.Entities;

namespace ComputerStore.Application.Services.Implementations;

public interface IStockImportService
{
    Task ImportStockAsync(IEnumerable<ImportProductDto> stockData);
}

public class StockImportService : IStockImportService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public StockImportService(IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task ImportStockAsync(IEnumerable<ImportProductDto> stockData)
    {
        // Load existing records to avoid excessive database calls
        var existingCategories = (await _categoryRepository.GetAllAsync()).ToList();
        var existingProducts = (await _productRepository.GetAllAsync()).ToList();

        foreach (var item in stockData)
        {
            var productCategories = new List<Category>();

            // 1. Resolve or Create Categories
            foreach (var catName in item.Categories)
            {
                var category = existingCategories.FirstOrDefault(c => c.Name.Equals(catName, StringComparison.OrdinalIgnoreCase));
                if (category == null)
                {
                    category = new Category { Name = catName, Description = "Auto-imported category" };
                    await _categoryRepository.AddAsync(category);
                    existingCategories.Add(category); // Add to local cache so we don't duplicate it in the same run
                }
                productCategories.Add(category);
            }

            // 2. Resolve or Create Product
            var product = existingProducts.FirstOrDefault(p => p.Name.Equals(item.Name, StringComparison.OrdinalIgnoreCase));
            
            if (product != null)
            {
                // Exists: Add to the quantity and update the price
                product.Quantity += item.Quantity;
                product.Price = item.Price;
                
                // Ensure all categories are linked
                foreach (var pc in productCategories)
                {
                    if (!product.Categories.Any(c => c.Name.Equals(pc.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        product.Categories.Add(pc);
                    }
                }
                await _productRepository.UpdateAsync(product);
            }
            else
            {
                // New: Create from scratch
                var newProduct = new Product
                {
                    Name = item.Name,
                    Price = item.Price,
                    Quantity = item.Quantity,
                    Categories = productCategories
                };
                await _productRepository.AddAsync(newProduct);
                existingProducts.Add(newProduct);
            }
        }
    }
}
