using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace projet_dotnet.Pages.FoundItems
{
    public class FoundItemDeleteModel : PageModel
    {
        private readonly IConfiguration _config;

        public int FoundItemID { get; set; }
        public string Title { get; set; } = string.Empty;

        public FoundItemDeleteModel(IConfiguration config)
        {
            _config = config;
        }

        public void OnGet(int id)
        {
            string conn = _config.GetConnectionString("DefaultConnection");
            using SqlConnection con = new(conn);
            con.Open();

            string sql = "SELECT Title FROM FoundItem WHERE FoundItemID=@id";
            using SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@id", id);

            using SqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                FoundItemID = id;
                Title = rd.IsDBNull(0) ? string.Empty : rd.GetString(0);
            }
        }

        public IActionResult OnPost(int FoundItemID)
        {
            string conn = _config.GetConnectionString("DefaultConnection");
            using SqlConnection con = new(conn);
            con.Open();

            string sql = "DELETE FROM FoundItem WHERE FoundItemID=@id";
            using SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@id", FoundItemID);
            cmd.ExecuteNonQuery();

            return RedirectToPage("Index");
        }
    }
}
