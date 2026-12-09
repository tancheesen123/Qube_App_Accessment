using Contracts.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Order.Core.Application.Common.Interfaces.Repositories;
using Order.Core.Domain.Entities;

namespace Order.Core.Application.OrderService.Consumers;

public class StockReservationFailedConsumer : IConsumer<StockReservationFailed>
{
    private readonly IOrderDbContext _context;

    public StockReservationFailedConsumer(IOrderDbContext context)
    {
        _context = context;
    }

    public async Task Consume(ConsumeContext<StockReservationFailed> context)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == context.Message.OrderId, context.CancellationToken);

        if (order is null)
        {
            return;
        }

        order.Status = OrderStatus.Rejected;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(context.CancellationToken);
    }
}
