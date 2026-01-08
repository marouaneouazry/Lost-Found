using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Database;
using projet_dotnet.Models;

namespace projet_dotnet.Pages.FoundItems
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        public CreateModel(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;
        }

        [BindProperty]
        public FoundItem FoundItem { get; set; } = new();

        [BindProperty]
        public List<IFormFile> Images { get; set; } = new();

        public List<Train> Trains { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            Trains = await _context.Trains.ToListAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Trains = await _context.Trains.ToListAsync();

            if (!ModelState.IsValid)
                return Page();

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge();

            FoundItem.UserId = user.Id;
            FoundItem.Status = "Available";

            _context.FoundItems.Add(FoundItem);
            await _context.SaveChangesAsync();

            // ? SAVE IMAGES
            if (Images.Any())
            {
                var uploadPath = Path.Combine(_environment.WebRootPath, "uploads");

                foreach (var image in Images)
                {
                    if (image.Length > 0)
                    {
                        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                        var filePath = Path.Combine(uploadPath, fileName);

                        using var stream = new FileStream(filePath, FileMode.Create);
                        await image.CopyToAsync(stream);

                        _context.ItemImages.Add(new ItemImage
                        {
                            ImageUrl = "/uploads/" + fileName,
                            FoundItemID = FoundItem.FoundItemID
                        });
                    }
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}
