using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projet_dotnet.Database;
using projet_dotnet.Models;

namespace projet_dotnet.Pages.LostItems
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
        public LostItem LostItem { get; set; } = new();

        // ? Uploaded images
        [BindProperty]
        public List<IFormFile>? Images { get; set; }

        // Train dropdown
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
            {
                return Page();
            }

            // Logged-in user
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            LostItem.UserId = user.Id;
            LostItem.Status = "Open";

            _context.LostItems.Add(LostItem);
            await _context.SaveChangesAsync();

            // ? SAVE IMAGES
            if (Images != null && Images.Count > 0)
            {
                foreach (var image in Images)
                {
                    if (image.Length > 0)
                    {
                        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                        var uploadPath = Path.Combine(
                            _environment.WebRootPath,
                            "uploads",
                            fileName);

                        using var stream = new FileStream(uploadPath, FileMode.Create);
                        await image.CopyToAsync(stream);

                        var itemImage = new ItemImage
                        {
                            ImageUrl = "/uploads/" + fileName,
                            LostItemID = LostItem.LostItemID
                        };

                        _context.ItemImages.Add(itemImage);
                    }
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}
