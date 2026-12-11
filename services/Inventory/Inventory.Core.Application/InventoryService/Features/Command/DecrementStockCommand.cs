using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Inventory.Core.Application.Common.Interfaces.Repositories;
using Inventory.Core.Application.InventoryService.DTOs;

namespace Inventory.Core.Application.InventoryService.Features.Command;

public class DecrementStockCommand : IRequest<DecrementStockResult>
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }

    public class DecrementStockCommandHandler : IRequestHandler<DecrementStockCommand, DecrementStockResult>
    {
        private readonly IInventoryDbContext _context;
        private readonly ILogger<DecrementStockCommandHandler> _logger;

        public DecrementStockCommandHandler(IInventoryDbContext context, ILogger<DecrementStockCommandHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<DecrementStockResult> Handle(DecrementStockCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var affected = await _context.Stocks
                    .Where(s => s.ProductId == command.ProductId && s.QuantityAvailable >= command.Quantity)
                    .ExecuteUpdateAsync(
                        s => s.SetProperty(x => x.QuantityAvailable, x => x.QuantityAvailable - command.Quantity)
                              .SetProperty(x => x.UpdatedAt, DateTime.UtcNow),
                        cancellationToken);

                if (affected > 0)
                {
                    return new DecrementStockResult { Success = true };
                }

                var exists = await _context.Stocks.AnyAsync(s => s.ProductId == command.ProductId, cancellationToken);
                var reason = exists ? "Insufficient stock" : "Product stock not found";

                _logger.LogWarning(
                    "DecrementStock failed for product {ProductId} (qty {Quantity}): {Reason}",
                    command.ProductId, command.Quantity, reason);

                return new DecrementStockResult
                {
                    Success = false,
                    Reason = reason
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DecrementStock failed unexpectedly for product {ProductId}", command.ProductId);
                throw;
            }
        }
    }
}
