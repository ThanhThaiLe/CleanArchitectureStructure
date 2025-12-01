using CleanArchitectureStructure.Domain.Enums;

namespace CleanArchitectureStructure.Application.Features.Products.Queries.GetProducts
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string SKU { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public ProductCategory Category { get; set; }
        public ProductStatus Status { get; set; }
    }
}
