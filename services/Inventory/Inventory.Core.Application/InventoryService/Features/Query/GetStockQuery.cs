using MediatR;
using Microsoft.EntityFrameworkCore;
using Inventory.Core.Application.Common.Interfaces.Repositories;
using Inventory.Core.Application.InventoryService.DTOs;

namespace Inventory.Core.Application.InventoryService.Features.Query;

public class GetStockQuery : IRequest<StockDto?>
{
    public Guid ProductId { get; set; }

    public class GetStockQueryHandler : IRequestHandler<GetStockQuery, StockDto?>
    {
        private readonly IInventoryDbContext _context;

        public GetStockQueryHandler(IInventoryDbContext context)
        {
            _context = context;
        }

        public async Task<StockDto?> Handle(GetStockQuery query, CancellationToken cancellationToken)
        {
            return await _context.Stocks
                .Where(s => s.ProductId == query.ProductId)
                .Select(s => new StockDto
                {
                    Id = s.Id,
                    ProductId = s.ProductId,
                    QuantityAvailable = s.QuantityAvailable
                })
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
