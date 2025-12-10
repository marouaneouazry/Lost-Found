using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

public class LostItemDeleteModel : PageModel
{
    public int LostItemID { get; set; }
    public string Title { get; set; }

    public void OnGet(int id)
    {
        string conn = "Data Source=TONSERVEUR\\SQLEXPRESS;Initial Catalog=LostFoundDB;Integrated Security=True";
        using SqlConnection con = new(conn);
        con.Open();

        string sql = "SELECT Title FROM LostItem WHERE LostItemID=@id";
        using SqlCommand cmd = new(sql, con);

        cmd.Parameters.AddWithValue("@id", id);

        using SqlDataReader rd = cmd.ExecuteReader();
        if (rd.Read())
        {
            LostItemID = id;
            Title = rd.GetString(0);
        }
    }

    public IActionResult OnPost(int LostItemID)
    {
        string conn = "Data Source=TONSERVEUR\\SQLEXPRESS;Initial Catalog=LostFoundDB;Integrated Security=True";
        using SqlConnection con = new(conn);
        con.Open();

        string sql = "DELETE FROM LostItem WHERE LostItemID=@id";
        using SqlCommand cmd = new(sql, con);

        cmd.Parameters.AddWithValue("@id", LostItemID);
        cmd.ExecuteNonQuery();

        return RedirectToPage("Index");
    }
}
