using BookStoreApi.Application.DTOs.Customers;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomersController : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateCustomer([FromBody] CreateCustomerRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // var customer = _customerService.Create(request);

            return Created("", null);
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetCustomerById(Guid id)
        {
            // var customer = _customerService.GetById(id);
            // if (customer == null) return NotFound();

            return Ok();
        }
    }
}
