using System.Text.Json;
using Shared.BookStore.Contracts.Dtos;
using Infrastructure.BookStore.Integration.Handlers;
using Polly;

namespace Infrastructure.BookStore.Integration.Services;

public interface IIsbnService
{
    Task<IsbnDto?> GetBookByIsbnAsync(string isbn);
}

public class IsbnService : IIsbnService
{
    private readonly HttpClient _httpClient;
    private readonly ResiliencePipeline<HttpResponseMessage> _resiliencePipeline;

    public IsbnService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _resiliencePipeline = ResilienceHandler.GetHttpRetryPolicy();
    }

    public async Task<IsbnDto?> GetBookByIsbnAsync(string isbn)
    {
        try
        {
            // Usando Google Books API com resiliência
            var response = await _resiliencePipeline.ExecuteAsync(async token =>
            {
                return await _httpClient.GetAsync($"volumes?q=isbn:{isbn}", token);
            });
            
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            var jsonDoc = JsonDocument.Parse(json);

            if (!jsonDoc.RootElement.TryGetProperty("items", out var items) || 
                items.GetArrayLength() == 0)
                return null;

            var firstBook = items[0];
            var volumeInfo = firstBook.GetProperty("volumeInfo");

            var isbnDto = new IsbnDto
            {
                Isbn = isbn
            };

            if (volumeInfo.TryGetProperty("title", out var title))
                isbnDto.Title = title.GetString() ?? string.Empty;

            if (volumeInfo.TryGetProperty("authors", out var authors) && authors.GetArrayLength() > 0)
                isbnDto.Author = string.Join(", ", authors.EnumerateArray().Select(a => a.GetString()));

            if (volumeInfo.TryGetProperty("publisher", out var publisher))
                isbnDto.Publisher = publisher.GetString() ?? string.Empty;

            if (volumeInfo.TryGetProperty("publishedDate", out var publishedDate))
            {
                if (DateTime.TryParse(publishedDate.GetString(), out var date))
                    isbnDto.PublicationDate = date;
            }

            if (volumeInfo.TryGetProperty("description", out var description))
                isbnDto.Description = description.GetString() ?? string.Empty;

            if (volumeInfo.TryGetProperty("language", out var language))
                isbnDto.Language = language.GetString() ?? string.Empty;

            if (volumeInfo.TryGetProperty("pageCount", out var pageCount))
                isbnDto.Pages = pageCount.GetInt32();

            if (volumeInfo.TryGetProperty("categories", out var categories))
                isbnDto.Categories = categories.EnumerateArray().Select(c => c.GetString() ?? string.Empty).ToArray();

            if (volumeInfo.TryGetProperty("imageLinks", out var imageLinks) && 
                imageLinks.TryGetProperty("thumbnail", out var thumbnail))
                isbnDto.ThumbnailUrl = thumbnail.GetString() ?? string.Empty;

            return isbnDto;
        }
        catch (Exception)
        {
            return null;
        }
    }
}
