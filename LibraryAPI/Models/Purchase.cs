namespace LibraryAPI.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
        public decimal AmountPaid { get; set; }
    }
}
