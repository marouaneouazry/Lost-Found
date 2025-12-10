using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace projet_dotnet.Pages.FoundItems
{
    public class FoundItemCreateModel : PageModel
    {
        private readonly IConfiguration _config;

        [BindProperty]
        public projet_dotnet.Models.FoundItem Item { get; set; } = new();

        public FoundItemCreateModel(IConfiguration config)
        {
            _config = config;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            string conn = _config.GetConnectionString("DefaultConnection");

            using SqlConnection con = new(conn);
            con.Open();

            string sql = "INSERT INTO FoundItem (Title, Location, FoundDate, Description, Status) VALUES (@t, @l, @d, @desc, @status)";
            using SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@t", Item.Title ?? string.Empty);
            cmd.Parameters.AddWithValue("@l", Item.Location ?? string.Empty);
            cmd.Parameters.AddWithValue("@d", Item.FoundDate);
            cmd.Parameters.AddWithValue("@desc", Item.Description ?? string.Empty);
            cmd.Parameters.AddWithValue("@status", Item.Status ?? "Disponible");

            cmd.ExecuteNonQuery();

            return RedirectToPage("Index");
        }
    }
}
