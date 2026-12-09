using MediatR;
using Microsoft.EntityFrameworkCore;
using Inventory.Core.Application.Common.Interfaces.Repositories;

namespace Inventory.Core.Application.InventoryService.Features.Command;

public class ReserveStockCommand : IRequest<ReserveStockResult>
{
    public Guid OrderId { get; set; }
    public List<ReserveStockItem> Items { get; set; } = new();

    public class ReserveStockCommandHandler : IRequestHandler<ReserveStockCommand, ReserveStockResult>
    {
        private readonly IInventoryDbContext _context;

        public ReserveStockCommandHandler(IInventoryDbContext context)
        {
            _context = context;
        }

        public async Task<ReserveStockResult> Handle(ReserveStockCommand command, CancellationToken cancellationToken)
        {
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
                    return new ReserveStockResult(false, $"Insufficient stock or unknown product: {item.ProductId}");
                }
            }

            await transaction.CommitAsync(cancellationToken);
            return new ReserveStockResult(true, null);
        }
    }
}

public record ReserveStockItem(Guid ProductId, int Quantity);

public record ReserveStockResult(bool Success, string? Reason);
