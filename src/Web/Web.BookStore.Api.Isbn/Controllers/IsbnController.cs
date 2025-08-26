using Infrastructure.BookStore.Integration.Services;
using Microsoft.AspNetCore.Mvc;
using Shared.BookStore.Contracts.Dtos;

namespace Web.BookStore.Api.Isbn.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class IsbnController : ControllerBase
{
    private readonly IIsbnService _isbnService;
    private readonly ILogger<IsbnController> _logger;

    public IsbnController(IIsbnService isbnService, ILogger<IsbnController> logger)
    {
        _isbnService = isbnService;
        _logger = logger;
    }

    /// <summary>
    /// Get book information by ISBN from external API
    /// </summary>
    /// <param name="isbn">Book ISBN (10 or 13 digits)</param>
    /// <returns>Book information from external source</returns>
    [HttpGet("{isbn}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IsbnDto>> GetBookByIsbn(string isbn)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return BadRequest("ISBN cannot be empty");

            // Basic ISBN validation
            var cleanIsbn = isbn.Replace("-", "").Replace(" ", "");
            if (cleanIsbn.Length != 10 && cleanIsbn.Length != 13)
                return BadRequest("ISBN must be 10 or 13 digits");

            var bookInfo = await _isbnService.GetBookByIsbnAsync(cleanIsbn);
            if (bookInfo == null)
                return NotFound($"No book found with ISBN {isbn}");

            return Ok(bookInfo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving book information for ISBN {ISBN}", isbn);
            return StatusCode(500, "Internal server error while fetching book information");
        }
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    /// <returns>API status</returns>
    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult HealthCheck()
    {
        return Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow, Service = "ISBN Lookup API" });
    }
}
