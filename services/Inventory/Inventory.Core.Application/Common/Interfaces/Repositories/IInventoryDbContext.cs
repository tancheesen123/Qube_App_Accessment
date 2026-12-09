using Microsoft.EntityFrameworkCore;
using Inventory.Core.Domain.Entities;

namespace Inventory.Core.Application.Common.Interfaces.Repositories;

public interface IInventoryDbContext
{
    DbSet<Stock> Stocks { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
