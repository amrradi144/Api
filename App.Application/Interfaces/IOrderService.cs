using App.Application.DTOs;


namespace App.Application.Interfaces
{
    public interface IOrderService
    {
        Task<List<OrderResponseDto>> GetAll(string userId);
        Task CreateOrderAsync(string userId,List<OrderItemDto> items);
         
        
    }
}
