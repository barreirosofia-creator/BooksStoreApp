using BookStoreApi.Application.DTOs.Books;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateBook([FromBody] CreateBookRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Acá luego irá el Application Service / Use Case
            // var result = _bookService.Create(request);

            return Created("", null);
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetBookById(Guid id)
        {
            // var book = _bookService.GetById(id);
            // if (book == null) return NotFound();

            return Ok();
        }
    }
}
