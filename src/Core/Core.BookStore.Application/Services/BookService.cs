using Core.BookStore.Domain.Entities;
using Core.BookStore.Domain.Interfaces;
using Shared.BookStore.Contracts.Dtos;

namespace Core.BookStore.Application.Services;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllBooksAsync();
    Task<BookDto?> GetBookByIdAsync(Guid id);
    Task<BookDto?> GetBookByIsbnAsync(string isbn);
    Task<IEnumerable<BookDto>> GetBooksByAuthorAsync(string author);
    Task<IEnumerable<BookDto>> GetBooksByCategoryAsync(string category);
    Task<BookDto> CreateBookAsync(CreateBookDto createBookDto);
    Task<BookDto> UpdateBookAsync(Guid id, UpdateBookDto updateBookDto);
    Task<bool> DeleteBookAsync(Guid id);
}

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
    {
        var books = await _bookRepository.GetAllAsync();
        return books.Select(MapToDto);
    }

    public async Task<BookDto?> GetBookByIdAsync(Guid id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        return book != null ? MapToDto(book) : null;
    }

    public async Task<BookDto?> GetBookByIsbnAsync(string isbn)
    {
        var book = await _bookRepository.GetByIsbnAsync(isbn);
        return book != null ? MapToDto(book) : null;
    }

    public async Task<IEnumerable<BookDto>> GetBooksByAuthorAsync(string author)
    {
        var books = await _bookRepository.GetByAuthorAsync(author);
        return books.Select(MapToDto);
    }

    public async Task<IEnumerable<BookDto>> GetBooksByCategoryAsync(string category)
    {
        var books = await _bookRepository.GetByCategoryAsync(category);
        return books.Select(MapToDto);
    }

    public async Task<BookDto> CreateBookAsync(CreateBookDto createBookDto)
    {
        if (await _bookRepository.ExistsByIsbnAsync(createBookDto.Isbn))
        {
            throw new InvalidOperationException($"Book with ISBN {createBookDto.Isbn} already exists.");
        }

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Isbn = createBookDto.Isbn,
            Title = createBookDto.Title,
            Author = createBookDto.Author,
            Publisher = createBookDto.Publisher,
            PublicationDate = createBookDto.PublicationDate,
            Price = createBookDto.Price,
            Description = createBookDto.Description,
            Category = createBookDto.Category,
            StockQuantity = createBookDto.StockQuantity,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsActive = 1
        };

        var createdBook = await _bookRepository.CreateAsync(book);
        return MapToDto(createdBook);
    }

    public async Task<BookDto> UpdateBookAsync(Guid id, UpdateBookDto updateBookDto)
    {
        var existingBook = await _bookRepository.GetByIdAsync(id);
        if (existingBook == null)
        {
            throw new InvalidOperationException($"Book with ID {id} not found.");
        }

        existingBook.Title = updateBookDto.Title;
        existingBook.Author = updateBookDto.Author;
        existingBook.Publisher = updateBookDto.Publisher;
        existingBook.PublicationDate = updateBookDto.PublicationDate;
        existingBook.Price = updateBookDto.Price;
        existingBook.Description = updateBookDto.Description;
        existingBook.Category = updateBookDto.Category;
        existingBook.StockQuantity = updateBookDto.StockQuantity;
        existingBook.IsActive = updateBookDto.IsActive ? 1 : 0;
        existingBook.UpdatedAt = DateTime.UtcNow;

        var updatedBook = await _bookRepository.UpdateAsync(existingBook);
        return MapToDto(updatedBook);
    }

    public async Task<bool> DeleteBookAsync(Guid id)
    {
        return await _bookRepository.DeleteAsync(id);
    }

    private static BookDto MapToDto(Book book)
    {
        return new BookDto
        {
            Id = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            Author = book.Author,
            Publisher = book.Publisher,
            PublicationDate = book.PublicationDate,
            Price = book.Price,
            Description = book.Description,
            Category = book.Category,
            StockQuantity = book.StockQuantity,
            IsActive = book.IsActive == 1
        };
    }
}
