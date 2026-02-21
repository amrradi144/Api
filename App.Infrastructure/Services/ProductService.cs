
using App.Application.DTOs;
using App.Application.Interfaces;
using App.Domain.Models;
using App.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        public ProductService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Product>> GetProductsAsync()
        {
            return await _context.Products.ToListAsync();

        }
        public async Task<Product> CreateProductsAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return product;
        }
        public async Task<Product> UpdateProductsAsync(int id, UpdateProdectDto dto)
        {
            var productUpdated = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (productUpdated == null)
                return null;

            productUpdated.Name = dto.Name;
            productUpdated.Price = dto.Price;
            productUpdated.Stock = dto.Stock;
            //_context.Products.Update(productUpdated);
            await _context.SaveChangesAsync();
            return productUpdated;
        }

        public async Task<bool> DeleteProduct(int id)
        {
            var productDeleted = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (productDeleted == null)
                return false;
            _context.Products.Remove(productDeleted);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
