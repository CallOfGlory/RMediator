using MediatR;
using WebApplication1.Commands.BookCommands;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Handlers.BookHandlers
{
    public class AddBookComandHandler : IRequestHandler<AddBookCommand, Book>
    {
        private readonly ApplicationContext _context;
        public AddBookComandHandler(ApplicationContext context)
        {
            _context = context;
        }
        public async Task<Book> Handle(AddBookCommand request, CancellationToken cancellationToken)
        {
            Book book = new Book
            {
                Title = request.Title,
                Author = request.Author,
                PublishedDate = new DateTime(request.PublicationYear, 1, 1)
            };
            _context.Books.Add(book);
            _context.SaveChanges();
            return book;
        }
    }
}
