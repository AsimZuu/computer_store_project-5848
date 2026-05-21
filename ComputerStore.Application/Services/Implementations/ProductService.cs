using AutoMapper;
using ComputerStore.Application.DTOs.Product;
using ComputerStore.Application.Interfaces;
using ComputerStore.Application.Services.Interfaces;
using ComputerStore.Domain.Entities;

namespace ComputerStore.Application.Services.Implementations;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;

    public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        var products = await _productRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<ProductDto>>(products);
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        return product == null ? null : _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto createDto)
    {
        var product = _mapper.Map<Product>(createDto);

        foreach (var categoryId in createDto.CategoryIds)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);
            if (category != null)
                product.Categories.Add(category);
        }

        await _productRepository.AddAsync(product);
        return _mapper.Map<ProductDto>(product);
    }

    public async Task UpdateProductAsync(int id, UpdateProductDto updateDto)
    {
        var existingProduct = await _productRepository.GetByIdAsync(id);
        if (existingProduct == null)
            throw new KeyNotFoundException($"Product with ID {id} not found.");

        _mapper.Map(updateDto, existingProduct);

        // Update categories
        existingProduct.Categories.Clear();
        foreach (var categoryId in updateDto.CategoryIds)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);
            if (category != null)
                existingProduct.Categories.Add(category);
        }

        await _productRepository.UpdateAsync(existingProduct);
    }

    public async Task DeleteProductAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            throw new KeyNotFoundException($"Product with ID {id} not found.");

        await _productRepository.DeleteAsync(product);
    }
}
