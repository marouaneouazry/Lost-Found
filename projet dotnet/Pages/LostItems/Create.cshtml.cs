using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace projet_dotnet.Pages.LostItems
{
    public class LostItemCreateModel : PageModel
    {
        private readonly IConfiguration _config;

        [BindProperty]
        public LostItem Item { get; set; } = new();

        public LostItemCreateModel(IConfiguration config)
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

            string sql = "INSERT INTO LostItem (Title, Location, LostDate, Description) VALUES (@t, @l, @d, @desc)";
            using SqlCommand cmd = new(sql, con);
            cmd.Parameters.AddWithValue("@t", Item.Title ?? string.Empty);
            cmd.Parameters.AddWithValue("@l", Item.Location ?? string.Empty);
            cmd.Parameters.AddWithValue("@d", Item.LostDate);
            cmd.Parameters.AddWithValue("@desc", Item.Description ?? string.Empty);
            cmd.ExecuteNonQuery();

            return RedirectToPage("Index");
        }
    }
}
