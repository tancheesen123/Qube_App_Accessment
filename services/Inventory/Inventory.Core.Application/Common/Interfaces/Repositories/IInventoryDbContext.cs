using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Inventory.Core.Domain.Entities;

namespace Inventory.Core.Application.Common.Interfaces.Repositories;

public interface IInventoryDbContext
{
    DbSet<StockEntity> Stocks { get; }
    DbSet<ProcessedOrderEntity> ProcessedOrders { get; }

    DatabaseFacade Database { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
