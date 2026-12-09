using Microsoft.EntityFrameworkCore;

namespace Product.Core.Application.Common.Interfaces.Repositories;

public interface IProductDbContext
{
    DbSet<Domain.Entities.Product> Products { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
