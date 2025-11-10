using LuxuryFlorist.Models;
using LuxuryFlorist.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LuxuryFlorist.Pages.BestSellers
{
    public class BestSellersModel : PageModel
    {
        private readonly IProductService _productService;
        public List<Product> Products { get; set; } = new();

        public BestSellersModel(IProductService productService)
        {
            _productService = productService;
        }

        public async Task OnGetAsync(string? category, string? occasion)
        {
            Products = (await _productService.SearchAsync(null, category, occasion))
                        .Where(p => p.IsBestSeller)
                        .ToList();
        }
    }
}
