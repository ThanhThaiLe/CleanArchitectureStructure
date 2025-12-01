using CleanArchitectureStructure.Application.Common.Models;
using CleanArchitectureStructure.Domain.Enums;
using MediatR;

namespace CleanArchitectureStructure.Application.Features.Products.Commands.CreateProduct
{
    // ============================================
    // Application/Features/Products/Commands/CreateProduct
    // ============================================
    public record CreateProductCommand : IRequest<Result<Guid>>
    {
        public string Name { get; init; }
        public string Description { get; init; }
        public string SKU { get; init; }
        public decimal Price { get; init; }
        public string Currency { get; init; } = "VND";
        public int StockQuantity { get; init; }
        public ProductCategory Category { get; init; }
    }
}
