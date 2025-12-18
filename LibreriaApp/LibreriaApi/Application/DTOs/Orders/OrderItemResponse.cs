namespace BookStoreApi.Application.DTOs.Orders
{
    public class OrderItemResponse
    {
        public Guid BookId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal { get; set; }
    }
}
