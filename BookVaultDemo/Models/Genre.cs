namespace BookVaultDemo.Models
{
    public class Genre
    {
        public int GenreId { get; set; }

        public string Name { get; set; } = string.Empty;

        public List<Book> Books { get; set; } = new List<Book>();
    }
}