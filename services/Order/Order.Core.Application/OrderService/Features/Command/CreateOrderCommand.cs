using Contracts.Events;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Order.Core.Application.Common.Interfaces.ExternalServices;
using Order.Core.Application.Common.Interfaces.Repositories;
using Order.Core.Application.OrderService.DTOs;
using Order.Core.Domain.Entities;

namespace Order.Core.Application.OrderService.Features.Command;

public class CreateOrderCommand : IRequest<OrderDto>
{
    public List<CreateOrderItemRequest> Items { get; set; } = new();

    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
    {
        private readonly IOrderDbContext _context;
        private readonly IRequestClient<OrderCreated> _orderCreatedClient;
        private readonly IProductApiClient _productApiClient;
        private readonly IInventoryApiClient _inventoryApiClient;
        private readonly ILogger<CreateOrderCommandHandler> _logger;

        public CreateOrderCommandHandler(
            IOrderDbContext context,
            IRequestClient<OrderCreated> orderCreatedClient,
            IProductApiClient productApiClient,
            IInventoryApiClient inventoryApiClient,
            ILogger<CreateOrderCommandHandler> logger)
        {
            _context = context;
            _orderCreatedClient = orderCreatedClient;
            _productApiClient = productApiClient;
            _inventoryApiClient = inventoryApiClient;
            _logger = logger;
        }

        public async Task<OrderDto> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("=== Start CreateOrder ===");

                var order = new Core.Domain.Entities.OrderEntity
                {
                    Id = Guid.NewGuid(),
                    CreatedAt = DateTime.UtcNow,
                    Items = new List<OrderItemEntity>()
                };

                string? message = null;

                foreach (var item in command.Items)
                {
                    var product = await _productApiClient.GetProductAsync(item.ProductId, cancellationToken);

                    if (product is null)
                    {
                        message = $"Product {item.ProductId} was not found.";
                        _logger.LogWarning("Rejecting order {OrderId}: {Reason}", order.Id, message);
                        order.Status = OrderStatus.Rejected;
                        break;
                    }

                    var stock = await _inventoryApiClient.GetStockAsync(item.ProductId, cancellationToken);

                    if (stock is null || stock.QuantityAvailable < item.Quantity)
                    {
                        message = stock is null
                            ? $"No stock record exists for product {item.ProductId}."
                            : $"Insufficient stock for product {item.ProductId}: requested {item.Quantity}, available {stock.QuantityAvailable}.";
                        _logger.LogWarning("Rejecting order {OrderId}: {Reason}", order.Id, message);
                        order.Status = OrderStatus.Rejected;
                        break;
                    }

                    order.Items.Add(new OrderItemEntity
                    {
                        Id = Guid.NewGuid(),
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price
                    });
                }

                if (order.Status != OrderStatus.Rejected)
                {
                    order.Status = OrderStatus.Pending;
                }

                _context.Orders.Add(order);
                await _context.SaveChangesAsync(cancellationToken);

                if (order.Status == OrderStatus.Pending)
                {
                    var orderCreated = new OrderCreated(
                        order.Id,
                        order.Items.Select(i => new OrderCreatedItem(i.ProductId, i.Quantity)).ToList()
                    );

                    try
                    {
                        var response = await _orderCreatedClient.GetResponse<StockReserved, StockReservationFailed>(
                            orderCreated, cancellationToken);

                        order.Status = response.Is(out Response<StockReserved>? _)
                            ? OrderStatus.Confirmed
                            : OrderStatus.Rejected;
                        order.UpdatedAt = DateTime.UtcNow;
                        await _context.SaveChangesAsync(cancellationToken);

                        _logger.LogInformation(
                            "Order {OrderId} resolved to {Status} after stock reservation.",
                            order.Id, order.Status);
                    }
                    catch (RequestTimeoutException)
                    {
                        // Inventory didn't respond in time — order stays Pending. StockReservedConsumer /
                        // StockReservationFailedConsumer will update its status once the event arrives.
                        _logger.LogWarning(
                            "Stock reservation request timed out for order {OrderId}. Is RabbitMQ and " +
                            "Inventory.WebAPI running? Order left as Pending; status will update once " +
                            "Inventory responds.", order.Id);

                        message = "Stock reservation timed out waiting for Inventory (RabbitMQ may be " +
                                   "unreachable or Inventory.WebAPI may be down). The order is still Pending " +
                                   "and will update automatically once Inventory responds — poll GET /api/order/{id}.";
                    }
                }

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
                    }).ToList(),
                    Message = message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateOrder Error");
                throw;
            }
            
        }
    }
}
