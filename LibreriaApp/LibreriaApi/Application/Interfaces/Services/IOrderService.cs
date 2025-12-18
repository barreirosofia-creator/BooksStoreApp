using BookStoreApi.Application.DTOs.Orders;

namespace BookStoreApi.Application.Interfaces.Services
{
    public interface IOrderService
    {
        Task<Guid> CreateAsync(CreateOrderRequest request);
        Task<OrderResponse?> GetByIdAsync(Guid id);
    }
}
