using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Inventory.Core.Application.Common.Interfaces.Repositories;
using Inventory.Core.Application.InventoryService.DTOs;

namespace Inventory.Core.Application.InventoryService.Features.Query;

public class GetStockQuery : IRequest<StockDto?>
{
    public Guid ProductId { get; set; }

    public class GetStockQueryHandler : IRequestHandler<GetStockQuery, StockDto?>
    {
        private readonly IInventoryDbContext _context;
        private readonly ILogger<GetStockQueryHandler> _logger;

        public GetStockQueryHandler(IInventoryDbContext context, ILogger<GetStockQueryHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<StockDto?> Handle(GetStockQuery query, CancellationToken cancellationToken)
        {
            try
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetStock failed for product {ProductId}", query.ProductId);
                throw;
            }
        }
    }
}
