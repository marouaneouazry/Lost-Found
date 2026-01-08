using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Database;
using projet_dotnet.Models;

namespace projet_dotnet.Pages.LostItems
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<LostItem> LostItems { get; set; } = new List<LostItem>();

        public async Task OnGetAsync()
        {
            LostItems = await _context.LostItems
                .Include(l => l.Train)
                .OrderByDescending(l => l.LostDate)
                .ToListAsync();
        }
    }
}
