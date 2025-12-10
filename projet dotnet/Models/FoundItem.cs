using System.ComponentModel.DataAnnotations;

namespace projet_dotnet.Models
{
    public class FoundItem
    {
        public int FoundItemID { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime FoundDate { get; set; }

        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Disponible";
    }
}
