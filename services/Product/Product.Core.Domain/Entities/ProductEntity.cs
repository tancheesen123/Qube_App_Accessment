using Product.Core.Domain.Common;

namespace Product.Core.Domain.Entities;

public class ProductEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
}
