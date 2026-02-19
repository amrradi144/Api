using App.DTOs;
using App.Models;

namespace App.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetProductsAsync();
        Task<Product> CreateProductsAsync(Product product);

        Task<Product> UpdateProductsAsync(int id,UpdateProdectDto dto);
        Task<bool> DeleteProduct(int id);
    }
}
