using Inventory.Core.Domain.Common;

namespace Inventory.Core.Domain.Entities;

public class StockEntity : BaseEntity
{
    public Guid ProductId { get; set; }
    public int QuantityAvailable { get; set; }

    [System.ComponentModel.DataAnnotations.Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}
