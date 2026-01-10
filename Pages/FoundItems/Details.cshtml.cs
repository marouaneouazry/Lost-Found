using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Database;
using projet_dotnet.Models;

namespace projet_dotnet.Pages.FoundItems
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DetailsModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public FoundItem FoundItem { get; set; } = null!;
        
        public bool UserClaimed { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            
            FoundItem = await _context.FoundItems
                .Include(f => f.Train)
                .Include(f => f.User)
                .Include(f => f.Images) // ? LOAD IMAGES
                .FirstOrDefaultAsync(f => f.FoundItemID == id);

            if (FoundItem == null)
                return NotFound();

            // Check if user has already claimed this item
            if (user != null)
            {
                UserClaimed = await _context.Bookings
                    .AnyAsync(b => b.FoundItemID == id && b.UserId == user.Id);
            }

            return Page();
        }
    }
}
