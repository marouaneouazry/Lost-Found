using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Models;
using projet_dotnet.Database;

namespace projet_dotnet.Pages.Admin.FoundItems
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<FoundItem> FoundItems { get; set; } = new List<FoundItem>();

        public async Task OnGetAsync()
        {
            FoundItems = await _context.FoundItems
            .Include(f => f.User)   // ? LOAD USER
            .ToListAsync();
        }
    }
}
