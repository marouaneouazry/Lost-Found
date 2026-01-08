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

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public FoundItem FoundItem { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            FoundItem = await _context.FoundItems
                .Include(f => f.Train)
                .Include(f => f.User)
                .Include(f => f.Images) // ? LOAD IMAGES
                .FirstOrDefaultAsync(f => f.FoundItemID == id);

            if (FoundItem == null)
                return NotFound();

            return Page();
        }
    }
}
