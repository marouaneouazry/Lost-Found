using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace projet_dotnet.Pages.Admin.Users
{
    public class CreateModel : PageModel
    {
        private readonly IConfiguration _config;

        [BindProperty]
        public projet_dotnet.Models.UserModel User { get; set; } = new();

        public CreateModel(IConfiguration config)
        {
            _config = config;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            string conn = _config.GetConnectionString("DefaultConnection");

            using SqlConnection con = new(conn);
            con.Open();

            string sql = "INSERT INTO Users (FullName, Email) VALUES (@FullName, @Email)";
            using SqlCommand cmd = new(sql, con);
            cmd.Parameters.AddWithValue("@FullName", User.FullName ?? string.Empty);
            cmd.Parameters.AddWithValue("@Email", User.Email ?? string.Empty);
            cmd.ExecuteNonQuery();

            return RedirectToPage("/Admin/Users");
        }
    }

    
}