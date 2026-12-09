namespace Order.Core.Application.Common.Interfaces.ExternalServices;

public interface IProductApiClient
{
    Task<ProductInfo?> GetProductAsync(Guid productId, CancellationToken cancellationToken);
}

public record ProductInfo(Guid Id, decimal Price);
