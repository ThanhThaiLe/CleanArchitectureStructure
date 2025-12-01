using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureStructure.API.Controllers
{
    // ============================================
    // API/Controllers/OrdersController.cs
    // ============================================
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class OrdersController : BaseApiController
    {
        /// <summary>
        /// Tạo đơn hàng mới
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command)
        {
            var result = await Mediator.Send(command);

            if (result.IsSuccess)
                return CreatedAtAction(nameof(GetOrder), new { id = result.Data }, result.Data);

            return HandleResult(result);
        }

        /// <summary>
        /// Lấy chi tiết đơn hàng
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrder(Guid id)
        {
            var query = new GetOrderByIdQuery { Id = id };
            var result = await Mediator.Send(query);
            return HandleResult(result);
        }

        /// <summary>
        /// Xác nhận đơn hàng
        /// </summary>
        [HttpPost("{id:guid}/confirm")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> ConfirmOrder(Guid id)
        {
            var command = new ConfirmOrderCommand { OrderId = id };
            var result = await Mediator.Send(command);
            return HandleResult(result);
        }

        /// <summary>
        /// Hủy đơn hàng
        /// </summary>
        [HttpPost("{id:guid}/cancel")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> CancelOrder(Guid id)
        {
            var command = new CancelOrderCommand { OrderId = id };
            var result = await Mediator.Send(command);
            return HandleResult(result);
        }
    }

}
