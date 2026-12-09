using MediatR;
using Microsoft.EntityFrameworkCore;
using Order.Core.Application.Common.Interfaces.Repositories;
using Order.Core.Application.OrderService.DTOs;

namespace Order.Core.Application.OrderService.Features.Query;

public class GetOrderQuery : IRequest<OrderDto?>
{
    public Guid Id { get; set; }

    public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, OrderDto?>
    {
        private readonly IOrderDbContext _context;

        public GetOrderQueryHandler(IOrderDbContext context)
        {
            _context = context;
        }

        public async Task<OrderDto?> Handle(GetOrderQuery query, CancellationToken cancellationToken)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == query.Id, cancellationToken);

            if (order is null)
            {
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
    }
}
