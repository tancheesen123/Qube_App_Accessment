using MediatR;
using Microsoft.EntityFrameworkCore;
using Inventory.Core.Application.Common.Interfaces.Repositories;
using Inventory.Core.Application.InventoryService.DTOs;

namespace Inventory.Core.Application.InventoryService.Features.Query;

public class GetAllStockQuery : IRequest<List<StockDto>>
{
    public class GetAllStockQueryHandler : IRequestHandler<GetAllStockQuery, List<StockDto>>
    {
        private readonly IInventoryDbContext _context;

        public GetAllStockQueryHandler(IInventoryDbContext context)
        {
            _context = context;
        }

        public async Task<List<StockDto>> Handle(GetAllStockQuery query, CancellationToken cancellationToken)
        {
            return await _context.Stocks
                .Select(s => new StockDto
                {
                    Id = s.Id,
                    ProductId = s.ProductId,
                    QuantityAvailable = s.QuantityAvailable
                })
                .ToListAsync(cancellationToken);
        }
    }
}
