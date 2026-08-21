using LibraryAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.DTOs
{
    public class SubscribeDto
    {
        [Required]
        public SubscriptionType Type { get; set; }
    }
}
