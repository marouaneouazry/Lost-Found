using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using projet_dotnet.Database;


namespace projet_dotnet.Models
{
    public class Train
    {
        public int TrainId { get; set; }

        [Required]
        public string TrainNumber { get; set; } = string.Empty;
        // example: "9", "2", "A45"

        [Required]
        public string DepartureCity { get; set; } = string.Empty;
        // example: "Casa", "Fes"

        [Required]
        public string ArrivalCity { get; set; } = string.Empty;
        // example: "Kenitra", "Oujda"

        // Navigation properties
        public ICollection<LostItem>? LostItems { get; set; }
        public ICollection<FoundItem>? FoundItems { get; set; }
    }
}
