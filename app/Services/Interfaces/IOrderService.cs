using App.DTOs;

namespace App.Services.Interfaces
{
    public interface IOrderService
    {
        
        Task CreateOrderAsync(string userId,List<OrderItemDto> items);
         
        
    }
}
