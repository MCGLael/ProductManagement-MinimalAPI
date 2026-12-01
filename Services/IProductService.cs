using MinimalASPWEB.Models;

namespace MinimalASPWEB.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetItemAsync(int id);
        Task<Product?> AddItemAsync(Product product);

        Task<Product?> UpdateItemAsync(int id, Product product);

        Task<bool> DeleteItemAsync(int Id);
    }
}
