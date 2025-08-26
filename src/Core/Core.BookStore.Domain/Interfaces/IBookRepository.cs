using Core.BookStore.Domain.Entities;

namespace Core.BookStore.Domain.Interfaces;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(Guid id);
    Task<Book?> GetByIsbnAsync(string isbn);
    Task<IEnumerable<Book>> GetByAuthorAsync(string author);
    Task<IEnumerable<Book>> GetByCategoryAsync(string category);
    Task<Book> CreateAsync(Book book);
    Task<Book> UpdateAsync(Book book);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
    Task<bool> ExistsByIsbnAsync(string isbn);
}
