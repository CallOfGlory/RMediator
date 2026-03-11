using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Commands;
using WebApplication1.Commands.BookCommands;

namespace WebApplication1.Controllers
{
    public class BookController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BookController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> GetBooks()
        {
            var books = await _mediator.Send(new GetBooksQuery());
            return Ok(books);
        }

        public async Task<IActionResult> GetBookById(int id)
        {
            var book = await _mediator.Send(new GetBookByIdQuery(id));
            if (book == null)
            {
                return NotFound("Book not found.");
            }
            return Ok(book);
        }

        public async Task<IActionResult> AddBook([FromBody] AddBookCommand command)
        {
            if (command == null)
            {
                return BadRequest("Invalid book data.");
            }
            var book = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, book);
        }
    }
}
