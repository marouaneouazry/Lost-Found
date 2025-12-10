using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace projet_dotnet.Pages.Cart
{
    public class CartAddModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public CartAddModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult OnGet(int foundItemId)
        {
            // Recuperer userId depuis Session (fallback testUserId)
            int? userId = HttpContext.Session.GetInt32("UserID");
            int uid = userId ?? 1; // -> change 1 si tu veux un test different

            string conn = _configuration.GetConnectionString("DefaultConnection");
            using SqlConnection con = new(conn);
            con.Open();

            // 1) Verifier si le panier de l'utilisateur existe, sinon le creer
            string sqlCart = "SELECT CartID FROM Cart WHERE UserID = @uid";
            using SqlCommand cmd = new(sqlCart, con);
            cmd.Parameters.AddWithValue("@uid", uid);
            object res = cmd.ExecuteScalar();

            int cartId;
            if (res == null)
            {
                string insertCart = "INSERT INTO Cart (UserID) VALUES (@uid); SELECT SCOPE_IDENTITY();";
                using SqlCommand cmd2 = new(insertCart, con);
                cmd2.Parameters.AddWithValue("@uid", uid);
                cartId = Convert.ToInt32(cmd2.ExecuteScalar());
            }
            else
            {
                cartId = Convert.ToInt32(res);
            }

            // 2) Verifier si FoundItem existe et n'est pas deja dans le panier
            string check = "SELECT COUNT(1) FROM CartItem ci INNER JOIN FoundItem f ON ci.FoundItemID=f.FoundItemID WHERE ci.CartID=@cart AND ci.FoundItemID=@fid";
            using SqlCommand cmd3 = new(check, con);
            cmd3.Parameters.AddWithValue("@cart", cartId);
            cmd3.Parameters.AddWithValue("@fid", foundItemId);
            int exists = (int)cmd3.ExecuteScalar();

            if (exists == 0)
            {
                string insertItem = "INSERT INTO CartItem (CartID, FoundItemID) VALUES (@cart, @fid)";
                using SqlCommand cmd4 = new(insertItem, con);
                cmd4.Parameters.AddWithValue("@cart", cartId);
                cmd4.Parameters.AddWithValue("@fid", foundItemId);
                cmd4.ExecuteNonQuery();
            }

            // Rediriger vers le panier
            return RedirectToPage("/Cart/Index");
        }
    }
}
