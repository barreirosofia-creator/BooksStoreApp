namespace BookStoreApi.Application.DTOs.Orders
{
    public class CreateOrderItemRequest
    {
        public Guid BookId { get; set; }
        public int Quantity { get; set; }
    }
}
