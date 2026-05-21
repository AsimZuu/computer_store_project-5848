namespace ComputerStore.Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Required
    public string? Description { get; set; } // Optional
    
    // Many-to-Many relationship with Products
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
