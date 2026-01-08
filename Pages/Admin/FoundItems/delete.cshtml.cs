using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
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
                .FindAsync(FoundItem.FoundItemID);

            if (item != null)
            {
                _context.FoundItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}
