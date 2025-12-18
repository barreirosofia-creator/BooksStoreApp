using BookStoreApi.Application.DTOs.Customers;

namespace BookStoreApi.Application.Interfaces.Services
{
    public interface ICustomerService
    {
        Task<Guid> CreateAsync(CreateCustomerRequest request);
        Task<CustomerResponse?> GetByIdAsync(Guid id);
    }
}
