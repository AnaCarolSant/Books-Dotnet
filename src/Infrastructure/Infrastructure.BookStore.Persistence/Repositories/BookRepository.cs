using Core.BookStore.Domain.Entities;
using Core.BookStore.Domain.Interfaces;
using Infrastructure.BookStore.Persistence.Contexts;
using Infrastructure.BookStore.Integration.Handlers;
using Microsoft.EntityFrameworkCore;
using Polly;

namespace Infrastructure.BookStore.Persistence.Repositories;

public class BookRepository : IBookRepository
{
    private readonly BookStoreDbContext _context;
    private readonly ResiliencePipeline _resiliencePipeline;
    private readonly ResiliencePipeline _criticalPipeline;

    public BookRepository(BookStoreDbContext context)
    {
        _context = context;
        _resiliencePipeline = ResilienceHandler.GetDatabaseRetryPolicy();
        _criticalPipeline = ResilienceHandler.GetCriticalOperationPolicy();
    }

    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        return await _resiliencePipeline.ExecuteAsync(async token =>
        {
            return await _context.Books
                .OrderBy(b => b.Title)
                .ToListAsync(token);
        });
    }

    public async Task<Book?> GetByIdAsync(Guid id)
    {
        return await _resiliencePipeline.ExecuteAsync(async token =>
        {
            return await _context.Books
                .FirstOrDefaultAsync(b => b.Id == id, token);
        });
    }

    public async Task<Book?> GetByIsbnAsync(string isbn)
    {
        return await _resiliencePipeline.ExecuteAsync(async token =>
        {
            return await _context.Books
                .FirstOrDefaultAsync(b => b.Isbn == isbn, token);
        });
    }

    public async Task<IEnumerable<Book>> GetByAuthorAsync(string author)
    {
        return await _resiliencePipeline.ExecuteAsync(async token =>
        {
            return await _context.Books
                .Where(b => b.Author.Contains(author))
                .OrderBy(b => b.Title)
                .ToListAsync(token);
        });
    }

    public async Task<IEnumerable<Book>> GetByCategoryAsync(string category)
    {
        return await _resiliencePipeline.ExecuteAsync(async token =>
        {
            return await _context.Books
                .Where(b => b.Category == category)
                .OrderBy(b => b.Title)
                .ToListAsync(token);
        });
    }

    public async Task<Book> CreateAsync(Book book)
    {
        return await _criticalPipeline.ExecuteAsync(async token =>
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync(token);
            return book;
        });
    }

    public async Task<Book> UpdateAsync(Book book)
    {
        return await _criticalPipeline.ExecuteAsync(async token =>
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync(token);
            return book;
        });
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _criticalPipeline.ExecuteAsync(async token =>
        {
            var book = await _context.Books.FindAsync(new object[] { id }, token);
            if (book == null) return false;

            // Soft delete
            book.IsActive = 0;
            book.UpdatedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync(token);
            return true;
        });
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _resiliencePipeline.ExecuteAsync(async token =>
        {
            return await _context.Books
                .AnyAsync(b => b.Id == id, token);
        });
    }

    public async Task<bool> ExistsByIsbnAsync(string isbn)
    {
        return await _resiliencePipeline.ExecuteAsync(async token =>
        {
            return await _context.Books
                .AnyAsync(b => b.Isbn == isbn, token);
        });
    }
}
