using Contracts.Events;
using MassTransit;
using MediatR;
using Inventory.Core.Application.InventoryService.Features.Command;

namespace Inventory.Core.Application.InventoryService.Consumers;

public class OrderCreatedConsumer : IConsumer<OrderCreated>
{
    private readonly ISender _sender;

    public OrderCreatedConsumer(ISender sender)
    {
        _sender = sender;
    }

    public async Task Consume(ConsumeContext<OrderCreated> context)
    {
        var message = context.Message;

        var result = await _sender.Send(new ReserveStockCommand
        {
            OrderId = message.OrderId,
            Items = message.Items
                .Select(i => new ReserveStockItem(i.ProductId, i.Quantity))
                .ToList()
        });

        if (result.Success)
        {
            await context.Publish(new StockReserved(message.OrderId));
        }
        else
        {
            await context.Publish(new StockReservationFailed(message.OrderId, result.Reason ?? "Reservation failed"));
        }
    }
}
