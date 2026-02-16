using Microsoft.EntityFrameworkCore;

namespace LibraryMangementSystem.Models
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
                .HasData(
                    new Book
                    {
                        BookId = 1,
                        Title = "The Great Gatsby",
                        Author = "F. Scott Fitzgerald",
                        ISBN = "978-0743273565",
                        PublishedYear = 2004,
                        isAvailable = true
                    },
                    new Book
                    {
                        BookId = 2,
                        Title = "To Kill a Mockingbird",
                        Author = "Harper Lee",
                        ISBN = "978-0060935467",
                        PublishedYear = 1960,
                        isAvailable = true
                    },
                    new Book
                    { 
                        BookId = 3,
                        Title = "1984",
                        Author = "George Orwell",
                        ISBN = "978-0451524935",
                        PublishedYear = 1949,
                        isAvailable = true
                    }
                );
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }
    }
}
