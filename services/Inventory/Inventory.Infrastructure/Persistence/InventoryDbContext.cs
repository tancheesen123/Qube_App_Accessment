using Microsoft.EntityFrameworkCore;
using Inventory.Core.Application.Common.Interfaces.Repositories;
using Inventory.Core.Domain.Entities;

namespace Inventory.Infrastructure.Persistence;

public class InventoryDbContext : DbContext, IInventoryDbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options)
    {
    }

    public DbSet<StockEntity> Stocks => Set<StockEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StockEntity>(entity =>
        {
            entity.HasIndex(s => s.ProductId).IsUnique();
        });
    }
}
