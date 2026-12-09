using Microsoft.EntityFrameworkCore;
using Product.Core.Application.Common.Interfaces.Repositories;

namespace Product.Infrastructure.Persistence;

public class ProductDbContext : DbContext, IProductDbContext
{
    public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
    {
    }

    public DbSet<Core.Domain.Entities.ProductEntity> Products => Set<Core.Domain.Entities.ProductEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Core.Domain.Entities.ProductEntity>(entity =>
        {
            entity.Property(p => p.Price).HasPrecision(18, 2);
        });
    }
}
