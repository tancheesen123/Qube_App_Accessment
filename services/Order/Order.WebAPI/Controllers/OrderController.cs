using MediatR;
using Microsoft.AspNetCore.Mvc;
using Order.Core.Application.OrderService.Features.Command;
using Order.Core.Application.OrderService.Features.Query;

namespace Order.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrderController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderCommand command)
    {
        var result = await _mediator.Send(command);

        // Resolved synchronously (Confirmed/Rejected) within the request/response timeout → 201.
        // Inventory didn't respond in time → falls back to 202, client polls GetById for the outcome.
        return result.Status == "Pending"
            ? AcceptedAtAction(nameof(GetById), new { id = result.Id }, result)
            : CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetOrderQuery { Id = id });
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllOrderQuery());
        return Ok(result);
    }
}
