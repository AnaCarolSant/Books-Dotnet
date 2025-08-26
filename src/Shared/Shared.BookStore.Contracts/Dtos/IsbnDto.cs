namespace Shared.BookStore.Contracts.Dtos;

public class IsbnDto
{
    public string Isbn { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public DateTime? PublicationDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public int? Pages { get; set; }
    public string[] Categories { get; set; } = Array.Empty<string>();
    public string ThumbnailUrl { get; set; } = string.Empty;
}
