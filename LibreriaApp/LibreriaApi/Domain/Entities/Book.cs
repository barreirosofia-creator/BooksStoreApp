namespace LibreriaApi.Domain.Entities
{
    public class Book
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public string Author { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }

        private Book() { } // EF Core

        public Book(string title, string author, decimal price, int stock)
        {
            Id = Guid.NewGuid();
            Title = title;
            Author = author;
            Price = price;
            Stock = stock;
        }

        public void DecreaseStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero");

            if (Stock < quantity)
                throw new InvalidOperationException("Not enough stock");

            Stock -= quantity;
        }
    }
}

