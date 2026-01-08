using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using projet_dotnet.Database;

namespace projet_dotnet.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        [Required]
        public int FoundItemID { get; set; }

        [ForeignKey(nameof(FoundItemID))]
        public FoundItem? FoundItem { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.Now;

        // Pending | Approved | Rejected
        [Required]
        public string Status { get; set; } = "Pending";
    }
}
