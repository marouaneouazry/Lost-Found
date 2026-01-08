using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using projet_dotnet.Database;

namespace projet_dotnet.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string FullName { get; set; } = string.Empty;
        [MaxLength(20)]
        public string? Phone { get; set; }
        // Navigation properties
        public ICollection<LostItem>? LostItems { get; set; }
        public ICollection<FoundItem>? FoundItems { get; set; }
        public ICollection<Booking>? Bookings { get; set; }
        public ICollection<Notification>? Notifications { get; set; }
    }
}
