using WebApplication1.Models;

namespace WebApplication1.Interfaces
{
    public interface IBook
    {
        public Task<List<Book>> GetAllBooksAsync();
        public Task<Book?> GetBookByIdAsync(int id);
        public Task<Book> CreateBookAsync(Book book);
        public Task<bool> UpdateBookAsync(Book book);
        public Task<bool> DeleteBookAsync(int id);
    }
}
