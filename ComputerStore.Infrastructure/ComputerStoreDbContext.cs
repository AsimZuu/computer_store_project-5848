using ComputerStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ComputerStore.Infrastructure;

public class ComputerStoreDbContext : DbContext
{
    public ComputerStoreDbContext(DbContextOptions<ComputerStoreDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
}
