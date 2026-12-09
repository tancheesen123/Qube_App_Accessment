using Microsoft.EntityFrameworkCore;

namespace Product.Infrastructure.Persistence;

public class ProductDbContext : DbContext
{
    public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
    {
    }

    public DbSet<Core.Domain.Entities.Product> Products => Set<Core.Domain.Entities.Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Core.Domain.Entities.Product>(entity =>
        {
            entity.Property(p => p.Price).HasPrecision(18, 2);
        });
    }
}
