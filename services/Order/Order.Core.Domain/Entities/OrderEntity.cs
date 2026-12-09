using Order.Core.Domain.Common;

namespace Order.Core.Domain.Entities;

public enum OrderStatus
{
    Pending,
    Confirmed,
    Rejected
}

public class OrderEntity : BaseEntity
{
    public OrderStatus Status { get; set; }

    public List<OrderItemEntity> Items { get; set; } = new();
}
