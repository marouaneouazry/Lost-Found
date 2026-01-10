using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Database;
using projet_dotnet.Models;

namespace projet_dotnet.Pages.Bookings
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public IndexModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IList<Booking> Bookings { get; set; } = new List<Booking>();
        
        public int TotalClaims { get; set; }
        public int PendingClaims { get; set; }
        public int ApprovedClaims { get; set; }
        
        public Dictionary<string, string> Translations { get; set; } = new();

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return;

            // Get all bookings for the current user
            Bookings = await _context.Bookings
                .Include(b => b.FoundItem)
                .Where(b => b.UserId == user.Id)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            // Calculate statistics
            TotalClaims = Bookings.Count;
            PendingClaims = Bookings.Count(b => b.Status?.ToLower() == "pending");
            ApprovedClaims = Bookings.Count(b => b.Status?.ToLower() == "approved");

            // Add translations
            Translations = new Dictionary<string, string>
            {
                ["confirm-cancel"] = "Are you sure you want to cancel this claim?",
                ["no-claims-title"] = "No Claims Yet",
                ["no-claims-desc"] = "You haven't made any claims yet. Browse found items and claim what belongs to you.",
                ["browse-found-items"] = "Browse Found Items",
                ["total-claims"] = "Total Claims",
                ["pending-claims"] = "Pending",
                ["approved-claims"] = "Approved",
                ["your-claims"] = "Your Claims",
                ["refresh"] = "Refresh",
                ["item-details"] = "Item Details",
                ["claim-date"] = "Claim Date",
                ["status"] = "Status",
                ["actions"] = "Actions",
                ["view"] = "View",
                ["cancel"] = "Cancel",
                ["status-pending"] = "Pending",
                ["status-approved"] = "Approved",
                ["status-rejected"] = "Rejected",
                ["status-unknown"] = "Unknown"
            };
        }

        public async Task<IActionResult> OnPostCancelClaimAsync(int bookingId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.BookingId == bookingId && b.UserId == user.Id);

            if (booking == null) return NotFound();

            // Only allow cancellation of pending claims
            if (booking.Status?.ToLower() != "pending")
            {
                ModelState.AddModelError("", "Only pending claims can be cancelled.");
                await OnGetAsync();
                return Page();
            }

            booking.Status = "cancelled";
            await _context.SaveChangesAsync();

            TempData["Success"] = "Claim cancelled successfully.";
            return RedirectToPage();
        }
    }
}
