using MediatR;
using Microsoft.EntityFrameworkCore;
using Product.Core.Application.Common.Interfaces.Repositories;
using Product.Core.Application.ProductService.DTOs;

namespace Product.Core.Application.ProductService.Features.Query;

public class GetProductQuery : IRequest<ProductDto?>
{
    public Guid Id { get; set; }

    public class GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductDto?>
    {
        private readonly IProductDbContext _context;

        public GetProductQueryHandler(IProductDbContext context)
        {
            _context = context;
        }

        public async Task<ProductDto?> Handle(GetProductQuery query, CancellationToken cancellationToken)
        {
            return await _context.Products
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
        }
    }
}
