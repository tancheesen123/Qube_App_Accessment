using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Order.Core.Application.Common.Interfaces.Repositories;
using Order.Core.Application.OrderService.DTOs;

namespace Order.Core.Application.OrderService.Features.Query;

public class GetOrderQuery : IRequest<OrderDto?>
{
    public Guid Id { get; set; }

    public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, OrderDto?>
    {
        private readonly IOrderDbContext _context;
        private readonly ILogger<GetOrderQueryHandler> _logger;

        public GetOrderQueryHandler(IOrderDbContext context, ILogger<GetOrderQueryHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<OrderDto?> Handle(GetOrderQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.Items)
                    .FirstOrDefaultAsync(o => o.Id == query.Id, cancellationToken);

                if (order is null)
                {
                    _logger.LogWarning("GetOrder: order {OrderId} not found", query.Id);
                    return null;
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
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetOrder failed for order {OrderId}", query.Id);
                throw;
            }
        }
    }
}
