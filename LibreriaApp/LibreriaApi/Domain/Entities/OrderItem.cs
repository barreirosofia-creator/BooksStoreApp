namespace LibreriaApi.Domain.Entities
{
    public class OrderItem
    {
        public Guid Id { get; private set; }
        public Guid BookId { get; private set; }
        public decimal UnitPrice { get; private set; }
        public int Quantity { get; private set; }

        public decimal TotalPrice => UnitPrice * Quantity;

        private OrderItem() { } // EF Core

        public OrderItem(Guid bookId, decimal unitPrice, int quantity)
        {
            Id = Guid.NewGuid();
            BookId = bookId;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }
    }
}
