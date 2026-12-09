using MediatR;
using Order.Core.Application.Common.Interfaces.ExternalServices;
using Order.Core.Application.Common.Interfaces.Repositories;
using Order.Core.Application.OrderService.DTOs;
using Order.Core.Domain.Entities;

namespace Order.Core.Application.OrderService.Features.Command;

public class CreateOrderCommand : IRequest<OrderDto>
{
    public List<OrderItemDto> Items { get; set; } = new();

    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
    {
        private readonly IOrderDbContext _context;
        private readonly IInventoryApiClient _inventoryApiClient;

        public CreateOrderCommandHandler(IOrderDbContext context, IInventoryApiClient inventoryApiClient)
        {
            _context = context;
            _inventoryApiClient = inventoryApiClient;
        }

        public async Task<OrderDto> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
        {
            var order = new Core.Domain.Entities.Order
            {
                Id = Guid.NewGuid(),
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                Items = command.Items.Select(i => new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };

            var succeeded = new List<OrderItem>();

            foreach (var item in order.Items)
            {
                var decremented = await _inventoryApiClient.TryDecrementStockAsync(
                    item.ProductId, item.Quantity, cancellationToken);

                if (!decremented)
                {
                    foreach (var rollback in succeeded)
                    {
                        await _inventoryApiClient.IncrementStockAsync(
                            rollback.ProductId, rollback.Quantity, cancellationToken);
                    }

                    order.Status = OrderStatus.Rejected;
                    break;
                }

                succeeded.Add(item);
            }

            if (order.Status == OrderStatus.Pending)
            {
                order.Status = OrderStatus.Confirmed;
            }

            order.Items.ForEach(i => i.OrderId = order.Id);
            _context.Orders.Add(order);
            await _context.SaveChangesAsync(cancellationToken);

            return new OrderDto
            {
                Id = order.Id,
                Status = order.Status.ToString(),
                CreatedAt = order.CreatedAt,
                Items = order.Items.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };
        }
    }
}
