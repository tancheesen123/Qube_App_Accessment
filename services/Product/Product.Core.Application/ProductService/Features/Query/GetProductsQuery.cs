using MediatR;
using Microsoft.EntityFrameworkCore;
using Product.Core.Application.Common.Interfaces.Repositories;
using Product.Core.Application.ProductService.DTOs;

namespace Product.Core.Application.ProductService.Features.Query;

public class GetProductsQuery : IRequest<List<ProductDto>>
{
    public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, List<ProductDto>>
    {
        private readonly IProductDbContext _context;

        public GetProductsQueryHandler(IProductDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductDto>> Handle(GetProductsQuery query, CancellationToken cancellationToken)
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
    }
}
