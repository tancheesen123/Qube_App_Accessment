namespace Order.Core.Application.OrderService.DTOs;

public class CreateOrderItemRequest
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}
