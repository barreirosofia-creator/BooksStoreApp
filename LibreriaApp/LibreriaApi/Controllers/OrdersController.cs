using BookStoreApi.Application.DTOs.Orders;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateOrder([FromBody] CreateOrderRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // var order = _orderService.Create(request);

            return Created("", null);
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetOrderById(Guid id)
        {
            // var order = _orderService.GetById(id);
            // if (order == null) return NotFound();

            return Ok();
        }
    }
}
