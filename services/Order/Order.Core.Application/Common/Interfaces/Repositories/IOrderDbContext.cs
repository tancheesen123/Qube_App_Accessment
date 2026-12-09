using Microsoft.EntityFrameworkCore;
using Order.Core.Domain.Entities;

namespace Order.Core.Application.Common.Interfaces.Repositories;

public interface IOrderDbContext
{
    DbSet<Core.Domain.Entities.OrderEntity> Orders { get; }
    DbSet<OrderItemEntity> OrderItems { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
