using Biblioteca_cp4.Models;
using MongoDB.Driver;

namespace Biblioteca.Services
{
    public class BookService
    {
        private readonly IMongoCollection<Book> _books;

        public BookService(IMongoCollection<Book> books)
        {
            _books = books;
        }

        public async Task<List<Book>> GetAsync() =>
            await _books.Find(_ => true).ToListAsync();

        public async Task<Book> GetAsync(string id) =>
            await _books.Find(b => b.Id == id).FirstOrDefaultAsync();

        public async Task<Book> CreateAsync(Book book)
        {
            await _books.InsertOneAsync(book);
            return book;
        }

        public async Task UpdateAsync(string id, Book updated) =>
            await _books.ReplaceOneAsync(b => b.Id == id, updated);

        public async Task DeleteAsync(string id) =>
            await _books.DeleteOneAsync(b => b.Id == id);
    }
}