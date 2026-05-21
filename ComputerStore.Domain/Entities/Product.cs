namespace ComputerStore.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Required
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; } // Needed for the stock import requirement
    
    // List of categories per the project requirements
    public ICollection<Category> Categories { get; set; } = new List<Category>(); 
}
