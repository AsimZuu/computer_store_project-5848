namespace ComputerStore.Application.DTOs.Basket;

public class BasketItemRequestDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class BasketRequestDto
{
    public List<BasketItemRequestDto> Items { get; set; } = new List<BasketItemRequestDto>();
}
