using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public required string Title { get; set; }

        [Required, MaxLength(100)]
        public required string Author { get; set; }

        public string? Description { get; set; }

        public required string PdfUrl { get; set; }

        [Required]
        public decimal Price { get; set; }

        public bool IsFree { get; set; } = false;

        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
        public ICollection<ReadingActivity> ReadingActivities { get; set; } = new List<ReadingActivity>();
    }
}
