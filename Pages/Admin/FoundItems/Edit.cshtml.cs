using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Database;
using projet_dotnet.Models;

namespace projet_dotnet.Pages.Admin.FoundItems
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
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

        // ? YOUR METHOD — now correctly placed
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var existingItem = await _context.FoundItems
                .FirstOrDefaultAsync(f => f.FoundItemID == FoundItem.FoundItemID);

            if (existingItem == null)
                return NotFound();

            existingItem.Title = FoundItem.Title;
            existingItem.Description = FoundItem.Description;
            existingItem.UserId = FoundItem.UserId;
            existingItem.FoundDate = FoundItem.FoundDate;

            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
