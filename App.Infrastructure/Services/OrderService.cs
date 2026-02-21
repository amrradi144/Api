using App.Application.DTOs;
using App.Application.Interfaces;
using App.Domain.Models;
using App.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;
        public OrderService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<OrderResponseDto>> GetAll(string userId)
        {
            var userExists = await _context.Users
                .AnyAsync(u => u.Id == userId);

            if (!userExists)
                throw new Exception("User not found");
            var orders =  await _context.Orders.Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                .ThenInclude(o => o.Product)
                .ToListAsync();
            return orders.Select(order => new OrderResponseDto
            {
                TotalPrice = order.TotalPrice,
                Items = order.OrderItems.Select(x => new OrderItemResponseDto
                {
                    ProductId = x.ProductId,
                    Quantity = x.Quantity,
                    Price = x.Price
                }).ToList()
            }).ToList();

        }
        public async Task CreateOrderAsync(string userId, List<OrderItemDto> items)
        {
            var userExists = await _context.Users
                .AnyAsync(u => u.Id == userId);

            if (!userExists)
                throw new Exception("User not found");

            var order = new Order { UserId = userId };
            decimal total = 0;
            foreach (var item in items) 
            {
                var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == item.ProductId);
                if(product ==null || product.Stock < item.Quantity)
                    throw new Exception("Not enough stock");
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
