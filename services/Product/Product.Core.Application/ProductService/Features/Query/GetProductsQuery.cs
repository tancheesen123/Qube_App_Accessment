using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Product.Core.Application.Common.Interfaces.Repositories;
using Product.Core.Application.ProductService.DTOs;

namespace Product.Core.Application.ProductService.Features.Query;

public class GetProductsQuery : IRequest<List<ProductDto>>
{
    public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, List<ProductDto>>
    {
        private readonly IProductDbContext _context;
        private readonly ILogger<GetProductsQueryHandler> _logger;

        public GetProductsQueryHandler(IProductDbContext context, ILogger<GetProductsQueryHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<ProductDto>> Handle(GetProductsQuery query, CancellationToken cancellationToken)
        {
            try
            {
                return await _context.Products
                    .Select(p => new ProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Sku = p.Sku,
                        Description = p.Description,
                        Price = p.Price,
                        CreatedAt = p.CreatedAt
                    })
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetProducts failed");
                throw;
            }
        }
    }
}
