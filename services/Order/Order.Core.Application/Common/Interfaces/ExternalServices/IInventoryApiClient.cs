namespace Order.Core.Application.Common.Interfaces.ExternalServices;

public interface IInventoryApiClient
{
    Task<bool> TryDecrementStockAsync(Guid productId, int quantity, CancellationToken cancellationToken);

    Task IncrementStockAsync(Guid productId, int quantity, CancellationToken cancellationToken);
}
