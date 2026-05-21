namespace ComputerStore.Application.DTOs.Product;

public class ImportProductDto
{
    public string Name { get; set; } = string.Empty;
    public List<string> Categories { get; set; } = new List<string>();
    public double Price { get; set; }
    public int Quantity { get; set; }
}
