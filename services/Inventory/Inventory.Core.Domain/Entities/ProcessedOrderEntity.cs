using Inventory.Core.Domain.Common;

namespace Inventory.Core.Domain.Entities;

public class ProcessedOrderEntity : BaseEntity
{
    public Guid OrderId { get; set; }
    public bool Success { get; set; }
    public string? Reason { get; set; }
}
