using System.ComponentModel.DataAnnotations;

namespace projet_dotnet.Models
{
    public class UserModel
    {
        public int UserID { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
