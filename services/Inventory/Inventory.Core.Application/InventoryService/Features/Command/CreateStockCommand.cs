using MediatR;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<CreateStockCommandHandler> _logger;

        public CreateStockCommandHandler(IInventoryDbContext context, ILogger<CreateStockCommandHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<StockDto> Handle(CreateStockCommand command, CancellationToken cancellationToken)
        {
            try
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateStock failed for product {ProductId}", command.ProductId);
                throw;
            }
        }
    }
}
