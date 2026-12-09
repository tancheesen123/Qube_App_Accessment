namespace Inventory.Core.Application.InventoryService.DTOs;

public class DecrementStockResult
{
    public bool Success { get; set; }
    public string? Reason { get; set; }
}
