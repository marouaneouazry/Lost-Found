using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace projet_dotnet.Pages.LostItems
{
    public class LostItemDetailsModel : PageModel
    {
        private readonly IConfiguration _config;

        public string Title { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime LostDate { get; set; }
        public string Description { get; set; } = string.Empty;

        public LostItemDetailsModel(IConfiguration config)
        {
            _config = config;
        }

        public void OnGet(int id)
        {
            string conn = _config.GetConnectionString("DefaultConnection");

            using SqlConnection con = new(conn);
            con.Open();

            string sql = "SELECT Title, Location, LostDate, ISNULL(Description, '') FROM LostItem WHERE LostItemID=@id";
            using SqlCommand cmd = new(sql, con);
            cmd.Parameters.AddWithValue("@id", id);

            using SqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                Title = rd.IsDBNull(0) ? string.Empty : rd.GetString(0);
                Location = rd.IsDBNull(1) ? string.Empty : rd.GetString(1);
                LostDate = rd.IsDBNull(2) ? DateTime.MinValue : rd.GetDateTime(2);
                Description = rd.IsDBNull(3) ? string.Empty : rd.GetString(3);
            }
        }
    }
}
