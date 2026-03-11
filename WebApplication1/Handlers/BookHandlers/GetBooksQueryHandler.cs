using MediatR;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Commands;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Handlers.BookHandlers
{
    public class GetBooksQueryHandler : IRequestHandler<GetBooksQuery, List<Book>>
    {
        private readonly ApplicationContext _context;
        public GetBooksQueryHandler(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> Handle(GetBooksQuery request, CancellationToken cancellationToken)
        {
            List<Book> books = await _context.Books.ToListAsync();
            return books;
        }
    }
}
