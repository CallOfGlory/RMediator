using MediatR;
using WebApplication1.Models;

namespace WebApplication1.Commands.BookCommands
{
    public class GetBookByIdQuery : IRequest<Book>
    {
        public int Id { get; set; }
        public GetBookByIdQuery(int id)
        {
            Id = id;
        }
    }
}
