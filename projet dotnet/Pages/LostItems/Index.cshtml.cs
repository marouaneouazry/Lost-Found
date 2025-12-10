using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace projet_dotnet.Pages.LostItems
{
    public class LostItem
    {
        public int LostItemID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime LostDate { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class LostItemsIndexModel : PageModel
    {
        private readonly IConfiguration _config;
        public List<LostItem> LostItems { get; set; } = new();

        public LostItemsIndexModel(IConfiguration config)
        {
            _config = config;
        }

        public void OnGet()
        {
            string conn = _config.GetConnectionString("DefaultConnection");

            using SqlConnection con = new(conn);
            con.Open();

            string sql = "SELECT LostItemID, Title, Location, LostDate, ISNULL(Description, '') FROM LostItem ORDER BY LostDate DESC";
            using SqlCommand cmd = new(sql, con);
            using SqlDataReader rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                LostItems.Add(new LostItem
                {
                    LostItemID = rd.GetInt32(0),
                    Title = rd.IsDBNull(1) ? string.Empty : rd.GetString(1),
                    Location = rd.IsDBNull(2) ? string.Empty : rd.GetString(2),
                    LostDate = rd.IsDBNull(3) ? DateTime.MinValue : rd.GetDateTime(3),
                    Description = rd.IsDBNull(4) ? string.Empty : rd.GetString(4)
                });
            }
        }
    }
}
