using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using projet_dotnet.Database;

namespace projet_dotnet.Models
{
    public class ItemImage
    {
        [Key]
        public int ItemImageId { get; set; }

        [Required]
        public string ImageUrl { get; set; } = string.Empty;

        // Optional relations
        public int? LostItemID { get; set; }
        public LostItem? LostItem { get; set; }

        public int? FoundItemID { get; set; }
        public FoundItem? FoundItem { get; set; }
    }
}
