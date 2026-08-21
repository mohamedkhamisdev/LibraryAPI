namespace LibraryAPI.Models
{
    public class ReadingActivity
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public DateTime LastRead { get; set; } = DateTime.UtcNow;
        public int LastPage { get; set; }
        public bool IsCompleted { get; set; } = false;
    }
}
