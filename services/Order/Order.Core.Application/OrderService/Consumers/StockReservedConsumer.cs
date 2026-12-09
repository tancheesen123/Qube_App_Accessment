using Contracts.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Order.Core.Application.Common.Interfaces.Repositories;
using Order.Core.Domain.Entities;

namespace Order.Core.Application.OrderService.Consumers;

public class StockReservedConsumer : IConsumer<StockReserved>
{
    private readonly IOrderDbContext _context;

    public StockReservedConsumer(IOrderDbContext context)
    {
        _context = context;
    }

    public async Task Consume(ConsumeContext<StockReserved> context)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == context.Message.OrderId, context.CancellationToken);

        if (order is null)
        {
            return;
        }

        order.Status = OrderStatus.Confirmed;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(context.CancellationToken);
    }
}
