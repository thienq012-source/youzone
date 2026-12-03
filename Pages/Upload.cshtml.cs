using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using youzone.Models;
using youzone.Services;

namespace youzone.Pages;

public class UploadModel : PageModel
{
    private readonly DiecastCatalogService _catalog;
    private readonly IWebHostEnvironment _env;

    public UploadModel(DiecastCatalogService catalog, IWebHostEnvironment env)
    {
        _catalog = catalog;
        _env = env;
    }

    [BindProperty]
    public string CarName { get; set; } = string.Empty;

    [BindProperty]
    public string Series { get; set; } = "Mainline";

    [BindProperty]
    public string Category { get; set; } = "Mainline";

    [BindProperty]
    public decimal Price { get; set; } = 10.00m;

    [BindProperty]
    public string Condition { get; set; } = "Mint in Card";

    [BindProperty]
    public string Color { get; set; } = string.Empty;

    [BindProperty]
    public string SellerName { get; set; } = string.Empty;

    [BindProperty]
    public string Description { get; set; } = string.Empty;

    [BindProperty]
    public IFormFile? Photo { get; set; }

    [BindProperty]
    public string? ImageUrlInput { get; set; }

    public string? SuccessMessage { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(CarName) || Price <= 0)
        {
            ModelState.AddModelError("", "Please enter a valid car name and price.");
            return Page();
        }

        string finalImageUrl = "/favicon.ico";

        if (Photo != null && Photo.Length > 0)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "listings");
            if (!Directory.Exists(uploadsDir))
            {
                Directory.CreateDirectory(uploadsDir);
            }

            var fileName = Guid.NewGuid().ToString("N")[..8] + Path.GetExtension(Photo.FileName);
            var filePath = Path.Combine(uploadsDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await Photo.CopyToAsync(stream);
            }

            finalImageUrl = $"/uploads/listings/{fileName}";
        }
        else if (!string.IsNullOrWhiteSpace(ImageUrlInput))
        {
            finalImageUrl = ImageUrlInput.Trim();
        }

        var newCar = new HotWheelCar
        {
            Name = CarName.Trim(),
            Series = string.IsNullOrWhiteSpace(Series) ? "Custom" : Series.Trim(),
            Category = Category,
            Price = Price,
            Condition = Condition,
            Color = Color,
            SellerName = string.IsNullOrWhiteSpace(SellerName) ? "Anonymous Collector" : SellerName.Trim(),
            Description = Description,
            ImageUrl = finalImageUrl,
            Stock = 1,
            IsUserUploaded = true
        };

        _catalog.AddCar(newCar);

        return RedirectToPage("/Index");
    }
}
