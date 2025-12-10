using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace projet_dotnet.Pages.Admin
{
    public class UsersModel : PageModel
    {
        private readonly IConfiguration _config;
        public List<projet_dotnet.Models.UserModel> Users { get; set; } = new();

        public UsersModel(IConfiguration config)
        {
            _config = config;
        }

        public void OnGet()
        {
            string conStr = _config.GetConnectionString("DefaultConnection");

            using SqlConnection con = new(conStr);
            con.Open();

            string sql = "SELECT UserID, FullName, Email FROM Users";

            using SqlCommand cmd = new(sql, con);
            using SqlDataReader rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                Users.Add(new projet_dotnet.Models.UserModel
                {
                    UserID = rd.GetInt32(0),
                    FullName = rd.GetString(1),
                    Email = rd.GetString(2)
                });
            }
        }
    }
}
