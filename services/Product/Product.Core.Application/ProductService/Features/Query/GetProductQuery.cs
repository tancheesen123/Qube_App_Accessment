using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Product.Core.Application.Common.Interfaces.Repositories;
using Product.Core.Application.ProductService.DTOs;

namespace Product.Core.Application.ProductService.Features.Query;

public class GetProductQuery : IRequest<ProductDto?>
{
    public Guid Id { get; set; }

    public class GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductDto?>
    {
        private readonly IProductDbContext _context;
        private readonly ILogger<GetProductQueryHandler> _logger;

        public GetProductQueryHandler(IProductDbContext context, ILogger<GetProductQueryHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ProductDto?> Handle(GetProductQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var product = await _context.Products
                    .Where(p => p.Id == query.Id)
                    .Select(p => new ProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Sku = p.Sku,
                        Description = p.Description,
                        Price = p.Price,
                        CreatedAt = p.CreatedAt
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (product is null)
                {
                    _logger.LogWarning("GetProduct: product {ProductId} not found", query.Id);
                }

                return product;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetProduct failed for product {ProductId}", query.Id);
                throw;
            }
        }
    }
}
