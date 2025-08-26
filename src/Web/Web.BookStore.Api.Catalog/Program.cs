using Core.BookStore.Application.Services;
using Core.BookStore.Domain.Interfaces;
using Infrastructure.BookStore.Persistence.Contexts;
using Infrastructure.BookStore.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

// Carregar variáveis do arquivo .env
try 
{
    DotNetEnv.Env.Load("../../../../.env");
}
catch 
{
    // Arquivo .env não encontrado, usar configurações padrão
}

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Database
builder.Services.AddDbContext<BookStoreDbContext>(options =>
    options.UseOracle(builder.Configuration.GetConnectionString("Default")));

// Repository and Services
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IBookService, BookService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
