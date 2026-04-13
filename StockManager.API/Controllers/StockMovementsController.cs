using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManager.Application.DTOs;
using StockManager.Application.Interfaces;

namespace StockManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StockMovementsController : ControllerBase
{
    private readonly IStockMovementService _movementService;

    public StockMovementsController(IStockMovementService movementService)
    {
        _movementService = movementService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<StockMovementDto>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] int? productId = null)
    {
        if (productId.HasValue)
        {
            var byProduct = await _movementService.GetByProductIdAsync(productId.Value);
            return Ok(byProduct);
        }
        var movements = await _movementService.GetAllAsync(UserId);
        return Ok(movements);
    }

    [HttpPost]
    [ProducesResponseType(typeof(StockMovementDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] CreateStockMovementDto dto)
    {
        try
        {
            var movement = await _movementService.CreateAsync(dto, UserId);
            return CreatedAtAction(nameof(GetAll), movement);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
