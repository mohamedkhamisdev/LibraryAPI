using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public required string FullName { get; set; }

        [Required, EmailAddress, MaxLength(255)]
        public required string Email { get; set; }

        [Required]
        public required string PasswordHash { get; set; }

        public bool IsVip { get; set; } = false;

        public DateTime? SubscriptionExpiry { get; set; }

        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
        public ICollection<ReadingActivity> ReadingActivities { get; set; } = new List<ReadingActivity>();
    }
}
