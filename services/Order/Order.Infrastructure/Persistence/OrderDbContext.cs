using Microsoft.EntityFrameworkCore;
using Order.Core.Application.Common.Interfaces.Repositories;
using Order.Core.Domain.Entities;

namespace Order.Infrastructure.Persistence;

public class OrderDbContext : DbContext, IOrderDbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
    {
    }

    public DbSet<Core.Domain.Entities.OrderEntity> Orders => Set<Core.Domain.Entities.OrderEntity>();
    public DbSet<OrderItemEntity> OrderItems => Set<OrderItemEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Core.Domain.Entities.OrderEntity>(entity =>
        {
            entity.HasMany(o => o.Items)
                  .WithOne()
                  .HasForeignKey(i => i.OrderId);
        });

        modelBuilder.Entity<OrderItemEntity>(entity =>
        {
            entity.Property(i => i.UnitPrice).HasPrecision(18, 2);
        });
    }
}
