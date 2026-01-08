using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Database;
using projet_dotnet.Models;

namespace projet_dotnet.Pages.Bookings
{
    [Authorize]
    public class MyBookingsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public MyBookingsModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IList<Booking> Bookings { get; set; } = new List<Booking>();

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            Bookings = await _context.Bookings
                .Include(b => b.FoundItem)
                .Where(b => b.UserId == user!.Id)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }
    }
}
