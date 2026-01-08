using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Database;
using projet_dotnet.Services;

namespace projet_dotnet.Pages.Admin.Bookings
{
    [Authorize(Roles = "Admin")]
    public class RejectModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public RejectModel(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.FoundItem)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.BookingId == id);

            if (booking == null)
                return NotFound();

            booking.Status = "Rejected";

            // Update found item status back to Available if it was claimed
            if (booking.FoundItem != null && booking.FoundItem.Status == "Claimed")
            {
                booking.FoundItem.Status = "Available";
            }

            await _context.SaveChangesAsync();

            // Send rejection email
            if (booking.User != null && booking.FoundItem != null)
            {
                try
                {
                    await _emailService.SendClaimRejectedEmailAsync(
                        booking.User.Email, 
                        booking.User.FullName, 
                        booking.FoundItem.Title);
                }
                catch (Exception ex)
                {
                    // Log the error but don't fail the operation
                    Console.WriteLine($"Failed to send rejection email: {ex.Message}");
                }
            }

            TempData["Message"] = "Booking rejected and email notification sent successfully!";
            return RedirectToPage("Index");
        }
    }
}
