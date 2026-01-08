using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using projet_dotnet.Models;
using projet_dotnet.Database;

namespace projet_dotnet.Pages.Admin.LostItems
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
        public LostItem LostItem { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            LostItem = await _context.LostItems.FindAsync(id);
            if (LostItem == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var item = await _context.LostItems.FindAsync(LostItem.LostItemID);
            if (item != null)
            {
                _context.LostItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}
