using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace projet_dotnet.Pages.FoundItems
{
    public class FoundItemDetailsModel : PageModel
    {
        private readonly IConfiguration _configuration;
        public projet_dotnet.Models.FoundItem FoundItem { get; set; }  // <- Utilise la classe centralisée FoundItem

        public FoundItemDetailsModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void OnGet(int id)
        {
            string conn = _configuration.GetConnectionString("DefaultConnection");

            using SqlConnection con = new(conn);
            con.Open();

            string sql = "SELECT FoundItemID, Title, Location, FoundDate, Description FROM FoundItem WHERE FoundItemID = @id";

            using SqlCommand cmd = new(sql, con);
            cmd.Parameters.AddWithValue("@id", id);

            using SqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                FoundItem = new projet_dotnet.Models.FoundItem
                {
                    FoundItemID = rd.GetInt32(0),
                    Title = rd.GetString(1),
                    Location = rd.GetString(2),
                    FoundDate = rd.GetDateTime(3),
                    Description = rd.IsDBNull(4) ? "" : rd.GetString(4)
                };
            }
        }
    }
}
