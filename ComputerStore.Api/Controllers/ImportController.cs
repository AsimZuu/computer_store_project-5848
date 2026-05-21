using ComputerStore.Application.DTOs.Product;
using ComputerStore.Application.Services.Implementations;
using Microsoft.AspNetCore.Mvc;

namespace ComputerStore.Api.Controllers;

[ApiController]
[Route("api/Products")] // Mounts perfectly alongside your existing ProductsController
public class ImportController : ControllerBase
{
    private readonly IStockImportService _importService;

    public ImportController(IStockImportService importService)
    {
        _importService = importService;
    }

    [HttpPost("import")]
    public async Task<IActionResult> ImportStock([FromBody] List<ImportProductDto> stockData)
    {
        if (stockData == null || !stockData.Any())
            return BadRequest(new { message = "No stock data provided." });

        await _importService.ImportStockAsync(stockData);
        return Ok(new { message = "Stock imported successfully!" });
    }
}
