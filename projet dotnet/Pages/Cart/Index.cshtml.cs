using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

public class CartItemView
{
    public int CartItemID { get; set; }
    public int FoundItemID { get; set; }
    public string Title { get; set; }
    public string Location { get; set; }
    public DateTime FoundDate { get; set; }
}

public class CartIndexModel : PageModel
{
    public List<CartItemView> Items = new();

    public IActionResult OnGet(int? removeId)
    {
        int? userId = HttpContext.Session.GetInt32("UserID");
        int uid = userId ?? 1;

        string connectionString = "Data Source=RAWANE_ABOUSSIF\\MSSQLSERVER01;Initial Catalog=LostFound;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";

        using SqlConnection con = new(connectionString);
        con.Open();

        // supprimer du panier
        if (removeId.HasValue)
        {
            string del = "DELETE FROM CartItem WHERE CartItemID=@id";
            using SqlCommand cmd = new(del, con);
            cmd.Parameters.AddWithValue("@id", removeId.Value);
            cmd.ExecuteNonQuery();
        }

        // récupérer le CartID
        string getCart = "SELECT CartID FROM Cart WHERE UserID=@uid";
        using SqlCommand cmd2 = new(getCart, con);
        cmd2.Parameters.AddWithValue("@uid", uid);
        object r = cmd2.ExecuteScalar();
        if (r == null) return Page();

        int cartId = Convert.ToInt32(r);

        // lire les items du panier
        string sql = @"
            SELECT ci.CartItemID, f.FoundItemID, f.Title, f.Location, f.FoundDate
            FROM CartItem ci
            INNER JOIN FoundItem f ON ci.FoundItemID = f.FoundItemID
            WHERE ci.CartID = @cart";

        using SqlCommand cmd3 = new(sql, con);
        cmd3.Parameters.AddWithValue("@cart", cartId);

        using SqlDataReader rd = cmd3.ExecuteReader();
        while (rd.Read())
        {
            Items.Add(new CartItemView
            {
                CartItemID = rd.GetInt32(0),
                FoundItemID = rd.GetInt32(1),
                Title = rd.GetString(2),
                Location = rd.GetString(3),
                FoundDate = rd.GetDateTime(4)
            });
        }

        return Page();
    }
}
