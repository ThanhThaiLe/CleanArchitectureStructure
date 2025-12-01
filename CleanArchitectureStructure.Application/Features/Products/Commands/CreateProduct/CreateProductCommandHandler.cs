using CleanArchitectureStructure.Application.Common.Interfaces;
using CleanArchitectureStructure.Application.Common.Models;
using CleanArchitectureStructure.Domain.Entities;
using CleanArchitectureStructure.Domain.ValueObjects;
using MediatR;

namespace CleanArchitectureStructure.Application.Features.Products.Commands.CreateProduct
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICacheService _cache;

        public CreateProductCommandHandler(IApplicationDbContext context, ICacheService cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken ct)
        {
            var product = Product.Create(
                request.Name, request.Description, request.SKU,
                new Money(request.Price, request.Currency),
                request.StockQuantity, request.Category);

            _context.Products.Add(product);
            await _context.SaveChangesAsync(ct);
            await _cache.RemoveByPrefixAsync("products:", ct);

            return Result<Guid>.Success(product.Id);
        }
    }


}
