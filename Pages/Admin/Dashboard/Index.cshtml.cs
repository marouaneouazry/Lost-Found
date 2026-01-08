using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Models;
using projet_dotnet.Database;

namespace projet_dotnet.Pages.Admin.Dashboard
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public int UsersCount { get; set; }
        public int LostItemsCount { get; set; }
        public int FoundItemsCount { get; set; }
        public int BookingsCount { get; set; }

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task OnGetAsync()
        {
            UsersCount = await _context.Users.CountAsync();
            LostItemsCount = await _context.LostItems.CountAsync();
            FoundItemsCount = await _context.FoundItems.CountAsync();
            BookingsCount = await _context.Bookings.CountAsync();
        }
    }
}
