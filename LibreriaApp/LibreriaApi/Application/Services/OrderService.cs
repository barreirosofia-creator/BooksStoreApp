using BookStoreApi.Application.DTOs.Orders;
using BookStoreApi.Application.Interfaces.Repositories;
using BookStoreApi.Application.Interfaces.Services;
using LibreriaApi.Domain.Entities;

namespace BookStoreApi.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IBookRepository _bookRepository;
        private readonly ICustomerRepository _customerRepository;

        public OrderService(
            IOrderRepository orderRepository,
            IBookRepository bookRepository,
            ICustomerRepository customerRepository)
        {
            _orderRepository = orderRepository;
            _bookRepository = bookRepository;
            _customerRepository = customerRepository;
        }

        public async Task<Guid> CreateAsync(CreateOrderRequest request)
        {
            var customer = await _customerRepository.GetByIdAsync(request.CustomerId)
                ?? throw new Exception("Customer not found");

            var order = new Order(customer.Id);

            foreach (var item in request.Items)
            {
                var book = await _bookRepository.GetByIdAsync(item.BookId)
                    ?? throw new Exception("Book not found");

                book.DecreaseStock(item.Quantity);

                order.AddItem(
                    book.Id,
                    book.Price,
                    item.Quantity
                );

                await _bookRepository.UpdateAsync(book);
            }

            await _orderRepository.AddAsync(order);
            return order.Id;
        }

        public async Task<OrderResponse?> GetByIdAsync(Guid id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null) return null;

            return new OrderResponse
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                TotalAmount = order.TotalAmount,
                CreatedAt = order.CreatedAt
            };
        }
    }
}
