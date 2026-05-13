using System.ComponentModel.DataAnnotations;

namespace BookVaultDemo.Models
{
    public class Book
    {
        public int BookId { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Author { get; set; } = string.Empty;

        public DateTime PublishedDate { get; set; }

        public bool IsAvailable { get; set; }

        public int GenreId { get; set; }

        public Genre? Genre { get; set; }
    }
}