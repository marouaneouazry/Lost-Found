using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using projet_dotnet.Database;
using projet_dotnet.Models;

namespace projet_dotnet.Pages.Admin.LostItems
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CreateModel(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [BindProperty]
        public LostItem LostItem { get; set; } = new();

        [BindProperty]
        public List<IFormFile> Images { get; set; } = new();

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            LostItem.Status = "Open";

            _context.LostItems.Add(LostItem);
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
                            LostItemID = LostItem.LostItemID
                        });
                    }
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}
