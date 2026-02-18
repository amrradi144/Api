using App.Models;

namespace App.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetProductsAsync();
        Task<Product> CreateProductsAsync(Product product);


    }
}
