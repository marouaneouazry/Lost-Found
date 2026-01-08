using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace projet_dotnet.Models
{
    public class FoundItem
    {
        [Key]
        public int FoundItemID { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime FoundDate { get; set; }

        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Available";

        // ? FIX: ignore during model binding + validation
        [BindNever]
        public string? UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a train")]
        public int TrainId { get; set; }

        [ForeignKey(nameof(TrainId))]
        public Train? Train { get; set; }

        public ICollection<Booking>? Bookings { get; set; }
        public ICollection<ItemImage>? Images { get; set; }
    }
}
