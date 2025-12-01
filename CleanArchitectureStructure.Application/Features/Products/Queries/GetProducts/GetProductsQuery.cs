using CleanArchitectureStructure.Application.Common.Models;
using CleanArchitectureStructure.Domain.Enums;
using MediatR;

namespace CleanArchitectureStructure.Application.Features.Products.Queries.GetProducts
{
    // ============================================
    // Application/Features/Products/Queries/GetProducts
    // ============================================
    public record GetProductsQuery : IRequest<Result<PaginatedList<ProductDto>>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 20;
        public string SearchTerm { get; init; }
        public ProductCategory? Category { get; init; }
        public ProductStatus? Status { get; init; }
        public decimal? MinPrice { get; init; }
        public decimal? MaxPrice { get; init; }
    }
}
