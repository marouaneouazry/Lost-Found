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
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CreateModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public FoundItem FoundItem { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int foundItemId)
        {
            FoundItem = await _context.FoundItems
                .FirstOrDefaultAsync(f => f.FoundItemID == foundItemId);

            if (FoundItem == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int foundItemId)
        {
            var user = await _userManager.GetUserAsync(User);

            var booking = new Booking
            {
                FoundItemID = foundItemId,
                UserId = user!.Id,
                Status = "Pending"
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            // Add success message and redirect to My Claims page
            TempData["Success"] = "Your claim has been submitted successfully! Please wait for admin approval.";
            return RedirectToPage("Index");
        }
    }
}
