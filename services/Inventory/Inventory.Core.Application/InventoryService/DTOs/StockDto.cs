namespace Inventory.Core.Application.InventoryService.DTOs;

public class StockDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public int QuantityAvailable { get; set; }
}
