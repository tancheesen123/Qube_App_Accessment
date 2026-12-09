using MediatR;
using Inventory.Core.Application.Common.Interfaces.Repositories;
using Inventory.Core.Application.InventoryService.DTOs;
using Inventory.Core.Domain.Entities;

namespace Inventory.Core.Application.InventoryService.Features.Command;

public class CreateStockCommand : IRequest<StockDto>
{
    public Guid ProductId { get; set; }
    public int QuantityAvailable { get; set; }

    public class CreateStockCommandHandler : IRequestHandler<CreateStockCommand, StockDto>
    {
        private readonly IInventoryDbContext _context;

        public CreateStockCommandHandler(IInventoryDbContext context)
        {
            _context = context;
        }

        public async Task<StockDto> Handle(CreateStockCommand command, CancellationToken cancellationToken)
        {
            var stock = new StockEntity
            {
                Id = Guid.NewGuid(),
                ProductId = command.ProductId,
                QuantityAvailable = command.QuantityAvailable,
                CreatedAt = DateTime.UtcNow
            };

            _context.Stocks.Add(stock);
            await _context.SaveChangesAsync(cancellationToken);

            return new StockDto
            {
                Id = stock.Id,
                ProductId = stock.ProductId,
                QuantityAvailable = stock.QuantityAvailable
            };
        }
    }
}
