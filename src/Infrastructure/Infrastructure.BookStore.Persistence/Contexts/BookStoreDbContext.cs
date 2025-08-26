using Core.BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.BookStore.Persistence.Contexts;

public class BookStoreDbContext : DbContext
{
    public BookStoreDbContext(DbContextOptions<BookStoreDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("BOOKS");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasColumnName("ID")
                .HasDefaultValueSql("SYS_GUID()");

            entity.Property(e => e.Isbn)
                .HasColumnName("ISBN")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(e => e.Title)
                .HasColumnName("TITLE")
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(e => e.Author)
                .HasColumnName("AUTHOR")
                .HasMaxLength(300)
                .IsRequired();

            entity.Property(e => e.Publisher)
                .HasColumnName("PUBLISHER")
                .HasMaxLength(200);

            entity.Property(e => e.PublicationDate)
                .HasColumnName("PUBLICATION_DATE");

            entity.Property(e => e.Price)
                .HasColumnName("PRICE")
                .HasPrecision(10, 2);

            entity.Property(e => e.Description)
                .HasColumnName("DESCRIPTION")
                .HasMaxLength(2000);

            entity.Property(e => e.Category)
                .HasColumnName("CATEGORY")
                .HasMaxLength(100);

            entity.Property(e => e.StockQuantity)
                .HasColumnName("STOCK_QUANTITY")
                .HasDefaultValue(0);

            entity.Property(e => e.CreatedAt)
                .HasColumnName("CREATED_AT")
                .HasDefaultValueSql("SYSTIMESTAMP");

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("UPDATED_AT")
                .HasDefaultValueSql("SYSTIMESTAMP");

            entity.Property(e => e.IsActive)
                .HasColumnName("IS_ACTIVE")
                .HasColumnType("NUMBER(1)")
                .HasDefaultValue(1);

            // Índices
            entity.HasIndex(e => e.Isbn)
                .IsUnique()
                .HasDatabaseName("UK_BOOKS_ISBN");

            entity.HasIndex(e => e.Author)
                .HasDatabaseName("IDX_BOOKS_AUTHOR");

            entity.HasIndex(e => e.Category)
                .HasDatabaseName("IDX_BOOKS_CATEGORY");

            // Query Filter para soft delete - apenas registros ativos
            entity.HasQueryFilter(e => e.IsActive == 1);
        });
    }
}
