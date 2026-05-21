using System.ComponentModel.DataAnnotations;

namespace ComputerStore.Application.DTOs.Category;

public class UpdateCategoryDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
}
