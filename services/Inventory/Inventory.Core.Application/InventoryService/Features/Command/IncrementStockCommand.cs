using MediatR;
using Microsoft.EntityFrameworkCore;
using Inventory.Core.Application.Common.Interfaces.Repositories;

namespace Inventory.Core.Application.InventoryService.Features.Command;

public class IncrementStockCommand : IRequest<Unit>
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }

    public class IncrementStockCommandHandler : IRequestHandler<IncrementStockCommand, Unit>
    {
        private readonly IInventoryDbContext _context;

        public IncrementStockCommandHandler(IInventoryDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(IncrementStockCommand command, CancellationToken cancellationToken)
        {
            await _context.Stocks
                .Where(s => s.ProductId == command.ProductId)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(x => x.QuantityAvailable, x => x.QuantityAvailable + command.Quantity)
                          .SetProperty(x => x.UpdatedAt, DateTime.UtcNow),
                    cancellationToken);

            return Unit.Value;
        }
    }
}
