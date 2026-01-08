using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Database;
using projet_dotnet.Services;

namespace projet_dotnet.Pages.Admin.Bookings
{
    [Authorize(Roles = "Admin")]
    public class ApproveModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public ApproveModel(ApplicationDbContext context, IEmailService emailService)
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

            booking.Status = "Approved";

            if (booking.FoundItem != null)
            {
                booking.FoundItem.Status = "Claimed";
            }

            await _context.SaveChangesAsync();

            // Send approval email
            if (booking.User != null && booking.FoundItem != null)
            {
                try
                {
                    var stationInfo = $"{booking.FoundItem.Train?.DepartureCity} → {booking.FoundItem.Train?.ArrivalCity} Railway Station";
                    await _emailService.SendClaimApprovedEmailAsync(
                        booking.User.Email, 
                        booking.User.FullName, 
                        booking.FoundItem.Title, 
                        stationInfo);
                }
                catch (Exception ex)
                {
                    // Log the error but don't fail the operation
                    Console.WriteLine($"Failed to send approval email: {ex.Message}");
                }
            }

            TempData["Message"] = "Booking approved and email notification sent successfully!";
            return RedirectToPage("Index");
        }
    }
}
