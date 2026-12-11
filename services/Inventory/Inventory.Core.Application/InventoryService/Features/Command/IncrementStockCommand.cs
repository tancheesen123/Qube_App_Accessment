using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Inventory.Core.Application.Common.Interfaces.Repositories;

namespace Inventory.Core.Application.InventoryService.Features.Command;

public class IncrementStockCommand : IRequest<Unit>
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }

    public class IncrementStockCommandHandler : IRequestHandler<IncrementStockCommand, Unit>
    {
        private readonly IInventoryDbContext _context;
        private readonly ILogger<IncrementStockCommandHandler> _logger;

        public IncrementStockCommandHandler(IInventoryDbContext context, ILogger<IncrementStockCommandHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Unit> Handle(IncrementStockCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var affected = await _context.Stocks
                    .Where(s => s.ProductId == command.ProductId)
                    .ExecuteUpdateAsync(
                        s => s.SetProperty(x => x.QuantityAvailable, x => x.QuantityAvailable + command.Quantity)
                              .SetProperty(x => x.UpdatedAt, DateTime.UtcNow),
                        cancellationToken);

                if (affected == 0)
                {
                    _logger.LogWarning(
                        "IncrementStock had no effect: no stock record found for product {ProductId}",
                        command.ProductId);
                }

                return Unit.Value;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IncrementStock failed for product {ProductId}", command.ProductId);
                throw;
            }
        }
    }
}
