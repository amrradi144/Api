using App.Data;
using App.DTOs;
using App.Models;
using App.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace App.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;
        public OrderService(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateOrderAsync(string userId, List<OrderItemDto> items)
        {
            var order = new Order { UserId = userId };
            decimal total = 0;
            foreach (var item in items) 
            {
                var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == item.ProductId);
                if(product ==null || product.Stock < item.Quantity)
                    Console.WriteLine("invaild Product");

                product.Stock -= item.Quantity;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    Price = product.Price
                });
                total += product.Price * item.Quantity;
            }
            order.TotalPrice = total;

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
        }
    }
}
