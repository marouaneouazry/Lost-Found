using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Models;
using projet_dotnet.Database;


namespace projet_dotnet.Pages.Admin.LostItems
{
    [Authorize]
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
            .Include(f => f.User)   // ✅ LOAD USER
            .ToListAsync();
        }
    }
}
