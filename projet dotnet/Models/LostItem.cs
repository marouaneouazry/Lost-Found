using System.ComponentModel.DataAnnotations;

namespace projet_dotnet.Models
{
    public class LostItem
    {
        public int LostItemID { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime LostDate { get; set; }

        public string Description { get; set; } = string.Empty;
    }
}
