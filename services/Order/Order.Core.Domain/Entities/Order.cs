namespace Order.Core.Domain.Entities;

public enum OrderStatus
{
    Pending,
    Confirmed,
    Rejected
}

public class Order
{
    public Guid Id { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<OrderItem> Items { get; set; } = new();
}
