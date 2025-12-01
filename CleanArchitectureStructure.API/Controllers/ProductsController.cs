using CleanArchitectureStructure.Application.Common.Models;
using CleanArchitectureStructure.Application.Features.Products.Commands.CreateProduct;
using CleanArchitectureStructure.Application.Features.Products.Queries.GetProducts;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureStructure.API.Controllers
{

    // ============================================
    // API/Controllers/ProductsController.cs
    // ============================================
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ProductsController : BaseApiController
    {
        /// <summary>
        /// Lấy danh sách sản phẩm có phân trang và filter
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(PaginatedList<ProductDto>), StatusCodes.Status200OK)]
        [ResponseCache(Duration = 60, VaryByQueryKeys = new[] { "*" })]
        public async Task<IActionResult> GetProducts([FromQuery] GetProductsQuery query)
        {
            var result = await Mediator.Send(query);
            return HandleResult(result);
        }

        /// <summary>
        /// Lấy chi tiết sản phẩm theo ID
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ResponseCache(Duration = 300, VaryByQueryKeys = new[] { "id" })]
        public async Task<IActionResult> GetProduct(Guid id)
        {
            var query = new GetProductByIdQuery { Id = id };
            var result = await Mediator.Send(query);
            return HandleResult(result);
        }

        /// <summary>
        /// Tạo sản phẩm mới
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command)
        {
            var result = await Mediator.Send(command);

            if (result.IsSuccess)
                return CreatedAtAction(nameof(GetProduct), new { id = result.Data }, result.Data);

            return HandleResult(result);
        }

        /// <summary>
        /// Cập nhật sản phẩm
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] UpdateProductCommand command)
        {
            if (id != command.Id)
                return BadRequest("Product ID mismatch");

            var result = await Mediator.Send(command);
            return HandleResult(result);
        }

        /// <summary>
        /// Xóa sản phẩm (soft delete)
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var command = new DeleteProductCommand { Id = id };
            var result = await Mediator.Send(command);
            return HandleResult(result);
        }

        /// <summary>
        /// Tìm kiếm sản phẩm full-text
        /// </summary>
        [HttpGet("search")]
        [ProducesResponseType(typeof(List<ProductDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> SearchProducts([FromQuery] string term, [FromQuery] int limit = 20)
        {
            var query = new SearchProductsQuery { SearchTerm = term, Limit = limit };
            var result = await Mediator.Send(query);
            return HandleResult(result);
        }
    }

}
