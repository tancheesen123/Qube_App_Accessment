using MediatR;
using Microsoft.AspNetCore.Mvc;
using Inventory.Core.Application.InventoryService.Features.Command;
using Inventory.Core.Application.InventoryService.Features.Query;

namespace Inventory.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IMediator _mediator;

    public InventoryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStockCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetByProductId), new { productId = result.ProductId }, result);
    }

    [HttpGet("{productId:guid}")]
    public async Task<IActionResult> GetByProductId(Guid productId)
    {
        var result = await _mediator.Send(new GetStockQuery { ProductId = productId });
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllStockQuery());
        return Ok(result);
    }

    [HttpPost("decrement")]
    public async Task<IActionResult> Decrement([FromBody] DecrementStockCommand command)
    {
        var result = await _mediator.Send(command);
        return result.Success ? Ok(result) : Conflict(result);
    }

    [HttpPost("increment")]
    public async Task<IActionResult> Increment([FromBody] IncrementStockCommand command)
    {
        await _mediator.Send(command);
        return Ok();
    }
}
