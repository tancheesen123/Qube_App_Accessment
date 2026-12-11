using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Order.Core.Application.Common.Interfaces.Repositories;
using Order.Core.Application.OrderService.DTOs;

namespace Order.Core.Application.OrderService.Features.Query;

public class GetAllOrderQuery : IRequest<List<OrderDto>>
{
    public class GetAllOrderQueryHandler : IRequestHandler<GetAllOrderQuery, List<OrderDto>>
    {
        private readonly IOrderDbContext _context;
        private readonly ILogger<GetAllOrderQueryHandler> _logger;

        public GetAllOrderQueryHandler(IOrderDbContext context, ILogger<GetAllOrderQueryHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<OrderDto>> Handle(GetAllOrderQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var orders = await _context.Orders
                    .Include(o => o.Items)
                    .ToListAsync(cancellationToken);

                return orders.Select(order => new OrderDto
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
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAllOrder failed");
                throw;
            }
        }
    }
}
