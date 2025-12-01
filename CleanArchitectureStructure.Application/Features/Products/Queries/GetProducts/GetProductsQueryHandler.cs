using CleanArchitectureStructure.Application.Common.Interfaces;
using CleanArchitectureStructure.Application.Common.Models;
using CleanArchitectureStructure.Application.Common.Models.Collections;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;

namespace CleanArchitectureStructure.Application.Features.Products.Queries.GetProducts
{
    public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, Result<PaginatedList<ProductDto>>>
    {
        private readonly IReadDbContext _readDb;

        public GetProductsQueryHandler(IReadDbContext readDb)
        {
            _readDb = readDb;
        }

        public async Task<Result<PaginatedList<ProductDto>>> Handle(GetProductsQuery request, CancellationToken ct)
        {
            var filterBuilder = Builders<ProductReadModel>.Filter;
            var filters = new List<FilterDefinition<ProductReadModel>>();

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
                filters.Add(filterBuilder.Regex(x => x.Name, new BsonRegularExpression(request.SearchTerm, "i")));

            if (request.Category.HasValue)
                filters.Add(filterBuilder.Eq(x => x.Category, request.Category.Value));

            if (request.Status.HasValue)
                filters.Add(filterBuilder.Eq(x => x.Status, request.Status.Value));

            if (request.MinPrice.HasValue)
                filters.Add(filterBuilder.Gte(x => x.Price, request.MinPrice.Value));

            if (request.MaxPrice.HasValue)
                filters.Add(filterBuilder.Lte(x => x.Price, request.MaxPrice.Value));

            var finalFilter = filters.Any() ? filterBuilder.And(filters) : filterBuilder.Empty;

            var totalCount = await _readDb.Products.CountDocumentsAsync(finalFilter, cancellationToken: ct);

            var products = await _readDb.Products
                .Find(finalFilter)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Limit(request.PageSize)
                .ToListAsync(ct);

            var dtos = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                SKU = p.SKU,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                Category = p.Category,
                Status = p.Status
            }).ToList();

            var paginatedList = new PaginatedList<ProductDto>(dtos, (int)totalCount, request.PageNumber, request.PageSize);
            return Result<PaginatedList<ProductDto>>.Success(paginatedList);
        }
    }
}
