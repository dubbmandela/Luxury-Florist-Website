using LuxuryFlorist.Models;
using LuxuryFlorist.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LuxuryFlorist.Pages.Occasions
{
    public class OccasionsModel : PageModel
    {
        private readonly IProductService _productService;
        public List<Product> Products { get; set; } = new();
        public List<string> Categories { get; set; } = new();
        public List<string> Occasions { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? Query { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? Category { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? Occasion { get; set; }

        public OccasionsModel(IProductService productService) => _productService = productService;

        public async Task OnGetAsync()
        {
            // Filter products by selected occasion
            Products = (await _productService.SearchAsync(Query, Category, Occasion)).ToList();

            if (_productService is ProductJsonService jsonService)
            {
                Categories = await jsonService.GetCategoriesAsync();
                Occasions = await jsonService.GetOccasionsAsync();
            }
        }
    }
}
