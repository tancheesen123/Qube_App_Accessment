using MediatR;
using Microsoft.Extensions.Logging;
using Product.Core.Application.Common.Interfaces.Repositories;
using Product.Core.Application.ProductService.DTOs;

namespace Product.Core.Application.ProductService.Features.Command;

public class CreateProductCommand : IRequest<ProductDto>
{
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }

    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
    {
        private readonly IProductDbContext _context;
        private readonly ILogger<CreateProductCommandHandler> _logger;

        public CreateProductCommandHandler(IProductDbContext context, ILogger<CreateProductCommandHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ProductDto> Handle(CreateProductCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var product = new Core.Domain.Entities.ProductEntity
                {
                    Id = Guid.NewGuid(),
                    Name = command.Name,
                    Sku = command.Sku,
                    Description = command.Description,
                    Price = command.Price,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync(cancellationToken);

                return new ProductDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Sku = product.Sku,
                    Description = product.Description,
                    Price = product.Price,
                    CreatedAt = product.CreatedAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateProduct failed for SKU {Sku}", command.Sku);
                throw;
            }
        }
    }
}
