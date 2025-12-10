using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace projet_dotnet.Pages.FoundItems
{
    public class FoundItemEditModel : PageModel
    {
        private readonly IConfiguration _config;

        [BindProperty]
        public projet_dotnet.Models.FoundItem Item { get; set; } = new();

        public FoundItemEditModel(IConfiguration config)
        {
            _config = config;
        }

        public void OnGet(int id)
        {
            string conn = _config.GetConnectionString("DefaultConnection");
            using SqlConnection con = new(conn);
            con.Open();

            string sql = "SELECT FoundItemID, Title, Location, FoundDate, Description, ISNULL(Status, 'Disponible') FROM FoundItem WHERE FoundItemID=@id";
            using SqlCommand cmd = new(sql, con);
            cmd.Parameters.AddWithValue("@id", id);

            using SqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                Item.FoundItemID = rd.GetInt32(0);
                Item.Title = rd.IsDBNull(1) ? string.Empty : rd.GetString(1);
                Item.Location = rd.IsDBNull(2) ? string.Empty : rd.GetString(2);
                Item.FoundDate = rd.IsDBNull(3) ? DateTime.MinValue : rd.GetDateTime(3);
                Item.Description = rd.IsDBNull(4) ? string.Empty : rd.GetString(4);
                Item.Status = rd.IsDBNull(5) ? "Disponible" : rd.GetString(5);
            }
        }

        public IActionResult OnPost()
        {
            string conn = _config.GetConnectionString("DefaultConnection");
            using SqlConnection con = new(conn);
            con.Open();

            string sql = "UPDATE FoundItem SET Title=@t, Location=@l, FoundDate=@d, Description=@desc, Status=@status WHERE FoundItemID=@id";
            using SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@id", Item.FoundItemID);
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
