using LuxuryFlorist.Models;

namespace LuxuryFlorist.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<List<Product>> SearchAsync(string? query, string? category, string? occasion);
        Task<List<string>> GetCategoriesAsync();
        Task<List<string>> GetOccasionsAsync();
    }
}

