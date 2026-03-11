using MediatR;
using WebApplication1.Commands.BookCommands;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Handlers.BookHandlers
{
    public class GetBookByIdQueryHandler : IRequestHandler<GetBookByIdQuery, Book>
    {
        private readonly ApplicationContext _context;
        public GetBookByIdQueryHandler(ApplicationContext context)
        {
            _context = context;
        }
        public async Task<Book> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
        {
            Book? book = await _context.Books.FindAsync(request.Id);
            return book ?? throw new KeyNotFoundException($"Book with Id {request.Id} not found.");
        }
    }
}
