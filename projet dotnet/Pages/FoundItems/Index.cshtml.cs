using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

using projet_dotnet.Models;
namespace projet_dotnet.Pages.FoundItems
{
    public class FoundItemsIndexModel : PageModel
    {
        private readonly IConfiguration _config;
        public List<FoundItem> FoundItems { get; set; } = new();

        public FoundItemsIndexModel(IConfiguration config)
        {
            _config = config;
        }

        public void OnGet()
        {
            string conn = _config.GetConnectionString("DefaultConnection");

            using SqlConnection con = new(conn);
            con.Open();

            string sql = "SELECT FoundItemID, Title, Location, FoundDate, Description, ISNULL(Status, 'Disponible') FROM FoundItem ORDER BY FoundDate DESC";
            using SqlCommand cmd = new(sql, con);
            using SqlDataReader rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                FoundItems.Add(new FoundItem
                {
                    FoundItemID = rd.GetInt32(0),
                    Title = rd.IsDBNull(1) ? string.Empty : rd.GetString(1),
                    Location = rd.IsDBNull(2) ? string.Empty : rd.GetString(2),
                    FoundDate = rd.IsDBNull(3) ? DateTime.MinValue : rd.GetDateTime(3),
                    Description = rd.IsDBNull(4) ? string.Empty : rd.GetString(4),
                    Status = rd.IsDBNull(5) ? "Disponible" : rd.GetString(5)
                });
            }
        }
    }
}
