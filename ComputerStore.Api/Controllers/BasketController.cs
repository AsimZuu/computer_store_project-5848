using ComputerStore.Application.DTOs.Basket;
using ComputerStore.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ComputerStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BasketController : ControllerBase
{
    private readonly IBasketService _basketService;

    public BasketController(IBasketService basketService)
    {
        _basketService = basketService;
    }

    [HttpPost("calculate")]
    public async Task<ActionResult<BasketResultDto>> CalculateBasket([FromBody] BasketRequestDto request)
    {
        if (request == null || !request.Items.Any())
            return BadRequest(new { message = "Basket is empty." });

        try
        {
            var result = await _basketService.CalculateBasketAsync(request);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            // RULE 4: Meaningful error returned to user
            return BadRequest(new { error = ex.Message });
        }
    }
}
