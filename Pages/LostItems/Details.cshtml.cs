using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Database;
using projet_dotnet.Models;

namespace projet_dotnet.Pages.LostItems
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public LostItem LostItem { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            LostItem = await _context.LostItems
                .Include(l => l.Train)
                .Include(l => l.User)
                .Include(l => l.Images) // ? LOAD IMAGES
                .FirstOrDefaultAsync(l => l.LostItemID == id);

            if (LostItem == null)
                return NotFound();

            return Page();
        }
    }
}
