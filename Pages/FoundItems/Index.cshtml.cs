using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Database;
using projet_dotnet.Models;

namespace projet_dotnet.Pages.FoundItems
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public IndexModel(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IList<FoundItem> FoundItems { get; set; } = new List<FoundItem>();

        public async Task OnGetAsync()
        {
            FoundItems = await _context.FoundItems
                .Include(f => f.Train)
                .OrderByDescending(f => f.FoundDate)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostClaimAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge();

            // Get the found item
            var foundItem = await _context.FoundItems
                .FirstOrDefaultAsync(f => f.FoundItemID == id);

            if (foundItem == null || foundItem.Status != "Available")
                return RedirectToPage();

            // ?? CHECK: has this user already claimed this item?
            bool alreadyClaimed = await _context.Bookings.AnyAsync(b =>
                b.FoundItemID == id && b.UserId == user.Id);

            if (alreadyClaimed)
            {
                TempData["Message"] = "? You already claimed this item.";
                return RedirectToPage();
            }

            // Create booking
            var booking = new Booking
            {
                FoundItemID = foundItem.FoundItemID,
                UserId = user.Id,
                Status = "Pending",
                BookingDate = DateTime.Now
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            // ? Success message
            TempData["Message"] = "? Claim sent. Please wait for approval.";

            return RedirectToPage();
        }
    }
}
