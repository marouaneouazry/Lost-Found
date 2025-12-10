using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace projet_dotnet.Pages.Admin
{
    public class RequestsModel : PageModel
    {
        private readonly IConfiguration _config;
        private readonly ILogger<RequestsModel> _logger;

        public List<NotifModel> Notifs { get; set; } = new();

        public RequestsModel(IConfiguration config, ILogger<RequestsModel> logger)
        {
            _config = config;
            _logger = logger;
        }

        public void OnGet()
        {
            string conStr = _config.GetConnectionString("DefaultConnection");

            try
            {
                using SqlConnection con = new(conStr);
                con.Open();

                string sql = "SELECT NotificationID, UserID, Message, CreatedAt FROM Notification ORDER BY CreatedAt DESC";

                using SqlCommand cmd = new(sql, con);
                using SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    Notifs.Add(new NotifModel
                    {
                        NotificationID = rd.GetInt32(0),
                        UserID = rd.GetInt32(1),
                        Message = rd.IsDBNull(2) ? "" : rd.GetString(2),
                        CreatedAt = rd.GetDateTime(3)
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du chargement des notifications");
            }
        }

        public IActionResult OnPostAccept(int id)
        {
            string conStr = _config.GetConnectionString("DefaultConnection");
            try
            {
                using SqlConnection con = new(conStr);
                con.Open();

                string sel = "SELECT Message FROM Notification WHERE NotificationID = @id";
                using SqlCommand cmd = new(sel, con);
                cmd.Parameters.AddWithValue("@id", id);
                string message = cmd.ExecuteScalar() as string ?? string.Empty;

                // parse FoundItemIDs: expected format contains "FoundItemIDs: 1,2,3"
                var ids = ParseFoundIdsFromMessage(message);
                foreach (var fid in ids)
                {
                    using SqlCommand u = new("UPDATE FoundItem SET Status = @s WHERE FoundItemID = @fid", con);
                    u.Parameters.AddWithValue("@s", "EnDemande");
                    u.Parameters.AddWithValue("@fid", fid);
                    u.ExecuteNonQuery();
                }

                // mark notification as accepted by appending tag
                using SqlCommand up = new("UPDATE Notification SET Message = Message + ' [ACCEPTED]' WHERE NotificationID = @id", con);
                up.Parameters.AddWithValue("@id", id);
                up.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de l'acceptation de la demande");
            }

            return RedirectToPage();
        }

        public IActionResult OnPostRefuse(int id)
        {
            string conStr = _config.GetConnectionString("DefaultConnection");
            try
            {
                using SqlConnection con = new(conStr);
                con.Open();

                string sel = "SELECT Message FROM Notification WHERE NotificationID = @id";
                using SqlCommand cmd = new(sel, con);
                cmd.Parameters.AddWithValue("@id", id);
                string message = cmd.ExecuteScalar() as string ?? string.Empty;

                var ids = ParseFoundIdsFromMessage(message);
                foreach (var fid in ids)
                {
                    using SqlCommand u = new("UPDATE FoundItem SET Status = @s WHERE FoundItemID = @fid", con);
                    u.Parameters.AddWithValue("@s", "Disponible");
                    u.Parameters.AddWithValue("@fid", fid);
                    u.ExecuteNonQuery();
                }

                using SqlCommand up = new("UPDATE Notification SET Message = Message + ' [REFUSED]' WHERE NotificationID = @id", con);
                up.Parameters.AddWithValue("@id", id);
                up.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du refus de la demande");
            }

            return RedirectToPage();
        }

        private static List<int> ParseFoundIdsFromMessage(string message)
        {
            var result = new List<int>();
            if (string.IsNullOrEmpty(message))
                return result;

            var marker = "FoundItemIDs:";
            var idx = message.IndexOf(marker);
            if (idx < 0) return result;

            var part = message.Substring(idx + marker.Length);
            // remove non-digit and comma characters
            var ids = part.Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var s in ids)
            {
                if (int.TryParse(s.Trim(), out var v))
                    result.Add(v);
            }

            return result;
        }
    }

    public class NotifModel
    {
        public int NotificationID { get; set; }
        public int UserID { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
