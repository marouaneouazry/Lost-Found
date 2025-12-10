using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace projet_dotnet.Pages.FoundItems
{
    public class ChangeStatusModel : PageModel
    {
        private readonly IConfiguration _config;

        public ChangeStatusModel(IConfiguration config)
        {
            _config = config;
        }

        public IActionResult OnPost(int id, string status)
        {
            string conn = _config.GetConnectionString("DefaultConnection");
            using SqlConnection con = new(conn);
            con.Open();

            string sql = "UPDATE FoundItem SET Status = @status WHERE FoundItemID = @id";
            using SqlCommand cmd = new(sql, con);
            cmd.Parameters.AddWithValue("@status", status ?? "Disponible");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            return RedirectToPage("Index");
        }
    }
}