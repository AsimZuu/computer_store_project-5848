using System.ComponentModel.DataAnnotations;

namespace ComputerStore.Application.DTOs.Product;

public class UpdateProductDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    [Required(ErrorMessage = "Price is required.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }
    
    public int Quantity { get; set; }
    
    [Required(ErrorMessage = "At least one category ID is required.")]
    public List<int> CategoryIds { get; set; } = new List<int>();
}
