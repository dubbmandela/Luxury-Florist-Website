using System.Text.Json;
using LuxuryFlorist.Models;

namespace LuxuryFlorist.Services
{
    public class ProductJsonService : IProductService
    {
        private readonly IWebHostEnvironment _env;
        private readonly string _jsonPath;
        private List<Product>? _cache;

        public ProductJsonService(IWebHostEnvironment env)
        {
            _env = env;
            _jsonPath = Path.Combine(_env.WebRootPath, "data", "products.json");
        }

        public async Task<List<Product>> GetAllAsync()
        {
            if (_cache != null) return _cache;
            if (!File.Exists(_jsonPath)) return new List<Product>();

            using var stream = File.OpenRead(_jsonPath);
            var products = await JsonSerializer.DeserializeAsync<List<Product>>(stream,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            _cache = products ?? new List<Product>();
            return _cache;
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            var products = await GetAllAsync();
            return products.FirstOrDefault(p => p.Id == id);
        }

        public async Task<List<Product>> SearchAsync(string? query, string? category, string? occasion)
        {
            var products = await GetAllAsync();
            IEnumerable<Product> results = products;

            if (!string.IsNullOrWhiteSpace(query))
                results = results.Where(p =>
                    p.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    (p.Description?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false));

            if (!string.IsNullOrWhiteSpace(category))
                results = results.Where(p => p.Category?.Equals(category, StringComparison.OrdinalIgnoreCase) == true);

            if (!string.IsNullOrWhiteSpace(occasion))
                results = results.Where(p => p.Occasions?.Contains(occasion, StringComparison.OrdinalIgnoreCase) == true);

            return results.ToList();
        }

        public async Task<List<string>> GetCategoriesAsync()
        {
            var products = await GetAllAsync();
            return products.Select(p => p.Category).Where(c => !string.IsNullOrEmpty(c)).Distinct().ToList();
        }

        public async Task<List<string>> GetOccasionsAsync()
        {
            var products = await GetAllAsync();
            return products.SelectMany(p => p.Occasions?.Split(',') ?? new string[0])
                           .Select(o => o.Trim())
                           .Where(o => !string.IsNullOrEmpty(o))
                           .Distinct()
                           .ToList();
        }
    }
}
