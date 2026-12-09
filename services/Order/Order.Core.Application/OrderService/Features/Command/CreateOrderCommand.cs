using Contracts.Events;
using MassTransit;
using MediatR;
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
        private readonly IPublishEndpoint _publishEndpoint;

        public CreateOrderCommandHandler(IOrderDbContext context, IPublishEndpoint publishEndpoint)
        {
            _context = context;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<OrderDto> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
        {
            var order = new Core.Domain.Entities.OrderEntity
            {
                Id = Guid.NewGuid(),
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                Items = command.Items.Select(i => new OrderItemEntity
                {
                    Id = Guid.NewGuid(),
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };

            order.Items.ForEach(i => i.OrderId = order.Id);
            _context.Orders.Add(order);
            await _context.SaveChangesAsync(cancellationToken);

            await _publishEndpoint.Publish(new OrderCreated(
                order.Id,
                order.Items.Select(i => new OrderCreatedItem(i.ProductId, i.Quantity)).ToList()
            ), cancellationToken);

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
