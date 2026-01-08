using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Database;
using projet_dotnet.Models;

namespace projet_dotnet.Pages.Admin.Bookings
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Booking> Bookings { get; set; } = new List<Booking>();

        public async Task OnGetAsync()
        {
            Bookings = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.FoundItem)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }
    }
}
