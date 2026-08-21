namespace LibraryAPI.Models
{
    public enum SubscriptionType
    {
        Monthly,
        Yearly
    }

    public class Subscription
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public SubscriptionType Type { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public decimal Price { get; set; }
        public bool IsActive => DateTime.UtcNow <= EndDate;
    }
}
