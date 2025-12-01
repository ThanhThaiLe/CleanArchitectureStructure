using CleanArchitectureStructure.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureStructure.API.Controllers
{// ============================================
 // API/Controllers/BaseApiController.cs
 // ============================================
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public abstract class BaseApiController : ControllerBase
    {
        private ISender _mediator;
        protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

        protected IActionResult HandleResult<T>(Result<T> result)
        {
            if (result.IsSuccess)
            {
                return result.Data != null ? Ok(result.Data) : NoContent();
            }

            return BadRequest(new { error = result.Error, errors = result.Error });
        }
    }
}
