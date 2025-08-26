<!-- Use this file to provide workspace-specific custom instructions to Copilot. For more details, visit https://code.visualstudio.com/docs/copilot/copilot-customization#_use-a-githubcopilotinstructionsmd-file -->

# BookStore Project Instructions

This is a .NET 8 Clean Architecture project for a Book Store system with the following structure:

## Architecture
- **Clean Architecture** with separate layers: Core, Infrastructure, Shared, and Web
- **SOLID Principles** implementation
- **Domain-Driven Design** patterns

## Project Structure
- `Core.BookStore.Domain`: Entities and domain interfaces (no external dependencies)
- `Core.BookStore.Application`: Business logic and application services
- `Infrastructure.BookStore.Persistence`: Oracle Database access using Entity Framework Core
- `Infrastructure.BookStore.Integration`: External API integrations with resilience patterns
- `Shared.BookStore.Contracts`: DTOs and contracts shared across layers
- `Web.BookStore.Api.Catalog`: WebAPI for book catalog operations (Oracle/EF Core)
- `Web.BookStore.Api.Isbn`: WebAPI for ISBN lookup (consumes Google Books API)
- `Web.BookStore.Mvc`: MVC frontend application

## Key Technologies
- .NET 8
- Entity Framework Core with Oracle
- Oracle Database
- HttpClient with resilience patterns
- Swagger/OpenAPI documentation
- Clean Architecture principles

## Coding Standards
- Use async/await for all data operations
- Implement proper exception handling
- Follow SOLID principles
- Use dependency injection
- Implement repository pattern
- Use DTOs for data transfer
- Apply domain-driven design patterns

## Database
- Oracle Database with Entity Framework Core
- Migrations for database schema management
- Proper indexing for performance
- Soft delete pattern for data integrity

## External Integrations
- Google Books API for ISBN lookup
- HttpClient with retry policies and timeouts
- Proper error handling for external service failures
