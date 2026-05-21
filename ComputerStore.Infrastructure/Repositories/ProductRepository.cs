using ComputerStore.Application.Interfaces;
using ComputerStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ComputerStore.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ComputerStoreDbContext _context;

    public ProductRepository(ComputerStoreDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products.Include(p => p.Categories).ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.Include(p => p.Categories).FirstOrDefaultAsync(p => p.Id == id);
    }
    
    public async Task<Product?> GetByNameAsync(string name)
    {
        return await _context.Products.Include(p => p.Categories).FirstOrDefaultAsync(p => p.Name == name);
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Product product)
    {
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }
}
