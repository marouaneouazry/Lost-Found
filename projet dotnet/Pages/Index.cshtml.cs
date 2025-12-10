using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace projet_dotnet.Pages  // <--- doit correspondre à ton projet
{
    public class IndexModel : PageModel
    {
        public List<FoundItemModel> LastFoundItems { get; set; } = new();

        public void OnGet()
        {
            string connectionString = "Data Source=RAWANE_ABOUSSIF\\MSSQLSERVER01;Initial Catalog=LostFound;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            string sql = @"SELECT TOP 3 FoundItemID, Title, Location 
                           FROM FoundItem ORDER BY FoundDate DESC";

            using SqlCommand cmd = new(sql, con);
            using SqlDataReader rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                LastFoundItems.Add(new FoundItemModel
                {
                    FoundItemID = rd.GetInt32(0),
                    Title = rd.GetString(1),
                    Location = rd.GetString(2)
                });
            }
        }
    }

    public class FoundItemModel
    {
        public int FoundItemID { get; set; }
        public string Title { get; set; }
        public string Location { get; set; }
    }
}
