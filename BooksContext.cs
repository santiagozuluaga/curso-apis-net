using Microsoft.EntityFrameworkCore;

namespace restapi;

public class BooksContext : DbContext
{
    public DbSet<Book> Books { get; set; }

    public BooksContext(DbContextOptions<BooksContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(book =>
        {
            book.ToTable("Book");
            book.HasKey(p => p.Id);

            book.Property(p => p.Title).IsRequired().HasMaxLength(200);

            book.Property(p => p.Author).IsRequired(true);

            book.Property(p => p.YearPublished).IsRequired(true);

        });

    }

}