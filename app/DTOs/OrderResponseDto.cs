namespace App.DTOs
{
    public class OrderResponseDto
    {
        public decimal TotalPrice { get; set; }
        public List<OrderItemResponseDto> Items { get; set; }
    }
}
