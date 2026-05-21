namespace ComputerStore.Application.DTOs.Basket;

public class BasketResultDto
{
    public double OriginalTotal { get; set; }
    public double DiscountApplied { get; set; }
    public double FinalTotal { get; set; }
    public string DiscountMessage { get; set; } = string.Empty;
}
