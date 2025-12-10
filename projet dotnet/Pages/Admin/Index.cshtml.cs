using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace projet_dotnet.Pages.Admin
{
    public class IndexModel : PageModel
    {
        private readonly IConfiguration _config;
        public int UserCount { get; set; }
        public int FoundCount { get; set; }
        public int LostCount { get; set; }

        public IndexModel(IConfiguration config)
        {
            _config = config;
        }

        public void OnGet()
        {
            string conStr = _config.GetConnectionString("DefaultConnection");

            using SqlConnection con = new(conStr);
            con.Open();

            using (SqlCommand cmd = new("SELECT COUNT(*) FROM Users", con))
                UserCount = (int)cmd.ExecuteScalar();

            using (SqlCommand cmd = new("SELECT COUNT(*) FROM FoundItem", con))
                FoundCount = (int)cmd.ExecuteScalar();

            using (SqlCommand cmd = new("SELECT COUNT(*) FROM LostItem", con))
                LostCount = (int)cmd.ExecuteScalar();
        }
    }
}
