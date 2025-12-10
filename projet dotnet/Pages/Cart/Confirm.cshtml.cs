using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Text;

public class CartConfirmModel : PageModel
{
    public IActionResult OnPost()
    {
        int? userId = HttpContext.Session.GetInt32("UserID");
        int uid = userId ?? 1;

        string conn = "Data Source=TONSERVEUR\\SQLEXPRESS;Initial Catalog=LostFoundDB;Integrated Security=True";
        using SqlConnection con = new(conn);
        con.Open();

        // Récupérer CartID
        string getCart = "SELECT CartID FROM Cart WHERE UserID=@uid";
        using SqlCommand cmd = new(getCart, con);
        cmd.Parameters.AddWithValue("@uid", uid);
        object r = cmd.ExecuteScalar();
        if (r == null)
        {
            // panier vide -> redirect
            return RedirectToPage("/Cart/Index");
        }
        int cartId = Convert.ToInt32(r);

        // Récupérer les FoundItemIDs du panier
        List<int> foundIds = new();
        string getItems = "SELECT FoundItemID FROM CartItem WHERE CartID=@cart";
        using SqlCommand cmd2 = new(getItems, con);
        cmd2.Parameters.AddWithValue("@cart", cartId);
        using SqlDataReader rd = cmd2.ExecuteReader();
        while (rd.Read())
        {
            foundIds.Add(rd.GetInt32(0));
        }
        rd.Close();

        if (foundIds.Count == 0) return RedirectToPage("/Cart/Index");

        // 1) Mettre à jour le status des objets trouvés
        string update = "UPDATE FoundItem SET Status = 'EnDemande' WHERE FoundItemID = @fid";
        foreach (var fid in foundIds)
        {
            using SqlCommand cmd3 = new(update, con);
            cmd3.Parameters.AddWithValue("@fid", fid);
            cmd3.ExecuteNonQuery();
        }

        // 2) Créer une notification pour l'admin (simple message listant les ids)
        string message = $"Nouvelle demande de récupération par User {uid} pour FoundItemIDs: {string.Join(",", foundIds)}";
        string insertNotif = "INSERT INTO Notification (UserID, Message) VALUES (@adminId, @msg)";
        // Ici on suppose que admin a UserID = 1 ; si ce n'est pas ton cas, adapte.
        int adminId = 1;
        using SqlCommand cmd4 = new(insertNotif, con);
        cmd4.Parameters.AddWithValue("@adminId", adminId);
        cmd4.Parameters.AddWithValue("@msg", message);
        cmd4.ExecuteNonQuery();

        // 3) Vider le panier (supprimer les CartItem)
        string delItems = "DELETE FROM CartItem WHERE CartID=@cart";
        using SqlCommand cmd5 = new(delItems, con);
        cmd5.Parameters.AddWithValue("@cart", cartId);
        cmd5.ExecuteNonQuery();

        // Option : supprimer le panier lui-même (facultatif)
        // string delCart = "DELETE FROM Cart WHERE CartID=@cart";
        // using SqlCommand cmd6 = new(delCart, con);
        // cmd6.Parameters.AddWithValue("@cart", cartId);
        // cmd6.ExecuteNonQuery();

        return RedirectToPage("/Cart/Index");
    }
}
