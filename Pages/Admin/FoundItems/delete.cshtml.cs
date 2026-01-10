using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Models;
using projet_dotnet.Database;

namespace projet_dotnet.Pages.Admin.FoundItems
{
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public FoundItem FoundItem { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            FoundItem = await _context.FoundItems.FindAsync(id);

            if (FoundItem == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var item = await _context.FoundItems
                .Include(f => f.Images)
                .FirstOrDefaultAsync(f => f.FoundItemID == FoundItem.FoundItemID);

            if (item != null)
            {
                // First delete all related images
                if (item.Images != null && item.Images.Any())
                {
                    _context.ItemImages.RemoveRange(item.Images);
                }
                
                // Then delete the found item
                _context.FoundItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}
