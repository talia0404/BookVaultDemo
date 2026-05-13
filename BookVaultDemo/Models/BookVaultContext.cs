using BookVaultDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace BookVaultDemo.Data
{
    public class BookVaultContext : DbContext
    {
        public BookVaultContext(DbContextOptions<BookVaultContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }

        public DbSet<Genre> Genres { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Genre>().HasData(
                new Genre { GenreId = 1, Name = "Fantasy" },
                new Genre { GenreId = 2, Name = "Science Fiction" },
                new Genre { GenreId = 3, Name = "Romance" },
                new Genre { GenreId = 4, Name = "Mystery" },
                new Genre { GenreId = 5, Name = "Biography" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    BookId = 1,
                    Title = "The Dragon's Crown",
                    Author = "Amara Stone",
                    PublishedDate = new DateTime(2021, 5, 12),
                    IsAvailable = true,
                    GenreId = 1
                },
                new Book
                {
                    BookId = 2,
                    Title = "Stars Beyond Earth",
                    Author = "Leo Carter",
                    PublishedDate = new DateTime(2023, 3, 20),
                    IsAvailable = false,
                    GenreId = 2
                },
                new Book
                {
                    BookId = 3,
                    Title = "Love in the Rain",
                    Author = "Mia Rose",
                    PublishedDate = new DateTime(2020, 8, 15),
                    IsAvailable = true,
                    GenreId = 3
                },
                new Book
                {
                    BookId = 4,
                    Title = "The Silent Witness",
                    Author = "Noah Blake",
                    PublishedDate = new DateTime(2022, 11, 2),
                    IsAvailable = false,
                    GenreId = 4
                },
                new Book
                {
                    BookId = 5,
                    Title = "Life of a Leader",
                    Author = "Sarah Miles",
                    PublishedDate = new DateTime(2019, 1, 25),
                    IsAvailable = true,
                    GenreId = 5
                }
            );
        }
    }
}