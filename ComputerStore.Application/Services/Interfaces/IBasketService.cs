using ComputerStore.Application.DTOs.Basket;

namespace ComputerStore.Application.Services.Interfaces;

public interface IBasketService
{
    Task<BasketResultDto> CalculateBasketAsync(BasketRequestDto request);
}
