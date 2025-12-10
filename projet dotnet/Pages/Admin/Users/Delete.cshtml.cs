using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace projet_dotnet.Pages.Admin.Users
{
    public class DeleteModel : PageModel
    {
        private readonly IConfiguration _config;

        [BindProperty]
        public projet_dotnet.Models.UserModel User { get; set; } = new();

        public DeleteModel(IConfiguration config)
        {
            _config = config;
        }

        public void OnGet(int id)
        {
            string conn = _config.GetConnectionString("DefaultConnection");
            using SqlConnection con = new(conn);
            con.Open();

            string sql = "SELECT UserID, FullName, Email FROM Users WHERE UserID = @id";
            using SqlCommand cmd = new(sql, con);
            cmd.Parameters.AddWithValue("@id", id);
            using SqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                User.UserID = rd.GetInt32(0);
                User.FullName = rd.IsDBNull(1) ? string.Empty : rd.GetString(1);
                User.Email = rd.IsDBNull(2) ? string.Empty : rd.GetString(2);
            }
        }

        public IActionResult OnPost()
        {
            string conn = _config.GetConnectionString("DefaultConnection");
            using SqlConnection con = new(conn);
            con.Open();

            string sql = "DELETE FROM Users WHERE UserID = @UserID";
            using SqlCommand cmd = new(sql, con);
            cmd.Parameters.AddWithValue("@UserID", User.UserID);
            cmd.ExecuteNonQuery();

            return RedirectToPage("/Admin/Users");
        }
    }
}