using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Database;
using projet_dotnet.Models;

namespace projet_dotnet.Pages.MyReports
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

        public IList<LostItem> MyLostItems { get; set; } = new List<LostItem>();
        public IList<FoundItem> MyFoundItems { get; set; } = new List<FoundItem>();
        public IList<Booking> MyBookings { get; set; } = new List<Booking>();

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            // 🟥 Lost items reported by me
            MyLostItems = await _context.LostItems
                .Include(l => l.Train)
                .Where(l => l.UserId == user!.Id)
                .OrderByDescending(l => l.LostDate)
                .ToListAsync();

            // 🟦 Found items reported by me
            MyFoundItems = await _context.FoundItems
                .Include(f => f.Train)
                .Where(f => f.UserId == user!.Id)
                .OrderByDescending(f => f.FoundDate)
                .ToListAsync();

            // 🟩 Claims I made
            MyBookings = await _context.Bookings
                .Include(b => b.FoundItem)
                    .ThenInclude(f => f!.Train)
                .Where(b => b.UserId == user!.Id)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }
    }
}
