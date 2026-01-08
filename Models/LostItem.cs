using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projet_dotnet.Models
{
    public class LostItem
    {
        [Key]
        public int LostItemID { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime LostDate { get; set; }

        public string Description { get; set; } = string.Empty;

        // Open | Matched | Closed
        public string Status { get; set; } = "Open";

        /* USER — SET SERVER SIDE */
        public string? UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        /* TRAIN — USER SELECTS */
        [Range(1, int.MaxValue, ErrorMessage = "Please select a train")]
        public int TrainId { get; set; }

        [ForeignKey(nameof(TrainId))]
        public Train? Train { get; set; }

        public ICollection<ItemImage>? Images { get; set; }
    }
}
