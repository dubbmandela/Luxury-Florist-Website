using LuxuryFlorist.Models;
using LuxuryFlorist.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LuxuryFlorist.Pages.Partial
{
    public class ProductFiltersModel : PageModel
    {
        private readonly IProductService _productService;

        public ProductFiltersModel(IProductService productService)
        {
            _productService = productService;
        }

        [BindProperty(SupportsGet = true)]
        public string? Query { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Category { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Occasion { get; set; }

        public List<Product> Products { get; set; } = new();
        public List<string> Categories { get; set; } = new();
        public List<string> Occasions { get; set; } = new();

        public async Task OnGetAsync()
        {
            // Load categories and occasions safely
            Categories = (await _productService.GetCategoriesAsync()) ?? new List<string>();
            Occasions = (await _productService.GetOccasionsAsync()) ?? new List<string>();

            // Get filtered products
            Products = await _productService.SearchAsync(Query, Category, Occasion);
        }
    }
}
