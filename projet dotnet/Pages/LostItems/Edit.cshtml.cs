using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace projet_dotnet.Pages.LostItems
{
    public class LostItemEditModel : PageModel
    {
        private readonly IConfiguration _config;

        [BindProperty]
        public LostItem Item { get; set; } = new();

        public LostItemEditModel(IConfiguration config)
        {
            _config = config;
        }

        public void OnGet(int id)
        {
            string conn = _config.GetConnectionString("DefaultConnection");
            using SqlConnection con = new(conn);
            con.Open();

            string sql = "SELECT LostItemID, Title, Location, LostDate, ISNULL(Description, '') FROM LostItem WHERE LostItemID=@id";
            using SqlCommand cmd = new(sql, con);
            cmd.Parameters.AddWithValue("@id", id);

            using SqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                Item.LostItemID = rd.GetInt32(0);
                Item.Title = rd.IsDBNull(1) ? string.Empty : rd.GetString(1);
                Item.Location = rd.IsDBNull(2) ? string.Empty : rd.GetString(2);
                Item.LostDate = rd.IsDBNull(3) ? DateTime.MinValue : rd.GetDateTime(3);
                Item.Description = rd.IsDBNull(4) ? string.Empty : rd.GetString(4);
            }
        }

        public IActionResult OnPost()
        {
            string conn = _config.GetConnectionString("DefaultConnection");
            using SqlConnection con = new(conn);
            con.Open();

            string sql = "UPDATE LostItem SET Title=@t, Location=@l, LostDate=@d, Description=@desc WHERE LostItemID=@id";
            using SqlCommand cmd = new(sql, con);
            cmd.Parameters.AddWithValue("@id", Item.LostItemID);
            cmd.Parameters.AddWithValue("@t", Item.Title ?? string.Empty);
            cmd.Parameters.AddWithValue("@l", Item.Location ?? string.Empty);
            cmd.Parameters.AddWithValue("@d", Item.LostDate);
            cmd.Parameters.AddWithValue("@desc", Item.Description ?? string.Empty);
            cmd.ExecuteNonQuery();

            return RedirectToPage("Index");
        }
    }
}
