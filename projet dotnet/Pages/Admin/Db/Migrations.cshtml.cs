using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using System.IO;

namespace projet_dotnet.Pages.Admin.Db
{
    public class MigrationsModel : PageModel
    {
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        public MigrationsModel(IConfiguration config, IWebHostEnvironment env)
        {
            _config = config;
            _env = env;
        }

        public IActionResult OnPost()
        {
            string scriptsPath = Path.Combine(_env.ContentRootPath, "Database");
            if (!Directory.Exists(scriptsPath))
            {
                TempData["Message"] = "Aucun dossier Database trouvé.";
                return RedirectToPage();
            }

            var files = Directory.GetFiles(scriptsPath, "*.sql");
            if (files.Length == 0)
            {
                TempData["Message"] = "Aucun script SQL trouvé dans Database/.";
                return RedirectToPage();
            }

            string conn = _config.GetConnectionString("DefaultConnection");
            try
            {
                using SqlConnection con = new(conn);
                con.Open();

                foreach (var f in files)
                {
                    string sql = System.IO.File.ReadAllText(f);
                    using SqlCommand cmd = new(sql, con);
                    cmd.ExecuteNonQuery();
                }

                TempData["Message"] = $"{files.Length} script(s) exécuté(s).";
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Erreur: " + ex.Message;
            }

            return RedirectToPage();
        }
    }
}
