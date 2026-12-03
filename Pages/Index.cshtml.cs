using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using youzone.Models;
using youzone.Services;

namespace youzone.Pages;

public class IndexModel : PageModel
{
    private readonly DiecastCatalogService _catalog;

    public IndexModel(DiecastCatalogService catalog)
    {
        _catalog = catalog;
    }

    public IReadOnlyList<HotWheelCar> Cars { get; set; } = new List<HotWheelCar>();

    [BindProperty(SupportsGet = true)]
    public string? Q { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; }

    public void OnGet()
    {
        Cars = _catalog.QueryCars(Q, Category).ToList();
    }
}
