using MediatR;
using Microsoft.EntityFrameworkCore;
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

        public DecrementStockCommandHandler(IInventoryDbContext context)
        {
            _context = context;
        }

        public async Task<DecrementStockResult> Handle(DecrementStockCommand command, CancellationToken cancellationToken)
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

            return new DecrementStockResult
            {
                Success = false,
                Reason = exists ? "Insufficient stock" : "Product stock not found"
            };
        }
    }
}
