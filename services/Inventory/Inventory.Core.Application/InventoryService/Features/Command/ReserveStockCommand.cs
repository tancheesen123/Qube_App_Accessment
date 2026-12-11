using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Inventory.Core.Application.Common.Interfaces.Repositories;
using Inventory.Core.Domain.Entities;

namespace Inventory.Core.Application.InventoryService.Features.Command;

public class ReserveStockCommand : IRequest<ReserveStockResult>
{
    public Guid OrderId { get; set; }
    public List<ReserveStockItem> Items { get; set; } = new();

    public class ReserveStockCommandHandler : IRequestHandler<ReserveStockCommand, ReserveStockResult>
    {
        private readonly IInventoryDbContext _context;
        private readonly ILogger<ReserveStockCommandHandler> _logger;

        public ReserveStockCommandHandler(IInventoryDbContext context, ILogger<ReserveStockCommandHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ReserveStockResult> Handle(ReserveStockCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var existing = await _context.ProcessedOrders
                    .FirstOrDefaultAsync(p => p.OrderId == command.OrderId, cancellationToken);

                if (existing is not null)
                {
                    _logger.LogInformation(
                        "ReserveStock: order {OrderId} already processed, returning recorded outcome ({Success})",
                        command.OrderId, existing.Success);
                    return new ReserveStockResult(existing.Success, existing.Reason);
                }

                await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

                foreach (var item in command.Items)
                {
                    var affected = await _context.Stocks
                        .Where(s => s.ProductId == item.ProductId && s.QuantityAvailable >= item.Quantity)
                        .ExecuteUpdateAsync(
                            s => s.SetProperty(x => x.QuantityAvailable, x => x.QuantityAvailable - item.Quantity)
                                  .SetProperty(x => x.UpdatedAt, DateTime.UtcNow),
                            cancellationToken);

                    if (affected == 0)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        var reason = $"Insufficient stock or unknown product: {item.ProductId}";
                        _logger.LogWarning("ReserveStock rejecting order {OrderId}: {Reason}", command.OrderId, reason);
                        return await RecordOutcomeAsync(command.OrderId, success: false, reason, transaction: null, cancellationToken);
                    }
                }

                _logger.LogInformation("ReserveStock reserved all items for order {OrderId}", command.OrderId);
                return await RecordOutcomeAsync(command.OrderId, success: true, reason: null, transaction, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ReserveStock failed unexpectedly for order {OrderId}", command.OrderId);
                throw;
            }
        }

        private async Task<ReserveStockResult> RecordOutcomeAsync(
            Guid orderId, bool success, string? reason, IDbContextTransaction? transaction, CancellationToken cancellationToken)
        {
            _context.ProcessedOrders.Add(new ProcessedOrderEntity
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                Success = success,
                Reason = reason,
                CreatedAt = DateTime.UtcNow
            });

            try
            {
                await _context.SaveChangesAsync(cancellationToken);

                if (transaction is not null)
                {
                    await transaction.CommitAsync(cancellationToken);
                }
            }
            catch (DbUpdateException)
            {
               
                if (transaction is not null)
                {
                    await transaction.RollbackAsync(cancellationToken);
                }

                var raced = await _context.ProcessedOrders
                    .FirstAsync(p => p.OrderId == orderId, cancellationToken);
                return new ReserveStockResult(raced.Success, raced.Reason);
            }

            return new ReserveStockResult(success, reason);
        }
    }
}

public record ReserveStockItem(Guid ProductId, int Quantity);

public record ReserveStockResult(bool Success, string? Reason);
