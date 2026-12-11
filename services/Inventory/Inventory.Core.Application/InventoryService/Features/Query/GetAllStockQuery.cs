using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Inventory.Core.Application.Common.Interfaces.Repositories;
using Inventory.Core.Application.InventoryService.DTOs;

namespace Inventory.Core.Application.InventoryService.Features.Query;

public class GetAllStockQuery : IRequest<List<StockDto>>
{
    public class GetAllStockQueryHandler : IRequestHandler<GetAllStockQuery, List<StockDto>>
    {
        private readonly IInventoryDbContext _context;
        private readonly ILogger<GetAllStockQueryHandler> _logger;

        public GetAllStockQueryHandler(IInventoryDbContext context, ILogger<GetAllStockQueryHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<StockDto>> Handle(GetAllStockQuery query, CancellationToken cancellationToken)
        {
            try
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAllStock failed");
                throw;
            }
        }
    }
}
