using MediatR;
using WebApplication1.Models;

namespace WebApplication1.Commands.BookCommands
{
    public class AddBookCommand : IRequest<Book>
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int PublicationYear { get; set; }
        public AddBookCommand(string title, string author, int publicationYear)
        {
            Title = title;
            Author = author;
            PublicationYear = publicationYear;
        }
    }
}
