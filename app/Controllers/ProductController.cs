using App.Application.DTOs;
using App.Domain.Models;
using App.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var prodects = await _productService.GetProductsAsync();
            return Ok(prodects);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProdectDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Stock = dto.Stock,
            };
            var Created = await _productService.CreateProductsAsync(product);
            return Ok(Created);
        }


        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id,[FromBody]UpdateProdectDto dto)
        {
            var product = await _productService.UpdateProductsAsync(id,dto);
            return Ok(product);
        }


        [Authorize(Roles = "Admin")]
        //[HttpDelete("id")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _productService.DeleteProduct(id);
            return Ok(product);
        }
    }
}
