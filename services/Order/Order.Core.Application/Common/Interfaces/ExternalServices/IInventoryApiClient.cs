namespace Order.Core.Application.Common.Interfaces.ExternalServices;

public interface IInventoryApiClient
{
    Task<StockInfo?> GetStockAsync(Guid productId, CancellationToken cancellationToken);
}

public record StockInfo(Guid ProductId, int QuantityAvailable);
