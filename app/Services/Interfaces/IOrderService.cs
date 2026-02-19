using App.DTOs;
using App.Models;

namespace App.Services.Interfaces
{
    public interface IOrderService
    {
        Task<List<OrderResponseDto>> GetAll(string userId);
        Task CreateOrderAsync(string userId,List<OrderItemDto> items);
         
        
    }
}
