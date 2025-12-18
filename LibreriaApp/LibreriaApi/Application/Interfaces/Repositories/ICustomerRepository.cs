using LibreriaApi.Domain.Entities;

namespace BookStoreApi.Application.Interfaces.Repositories
{
    public interface ICustomerRepository
    {
        Task AddAsync(Customer customer);
        Task<Customer?> GetByIdAsync(Guid id);
    }
}
