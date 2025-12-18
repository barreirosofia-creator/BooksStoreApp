using LibreriaApi.Domain.Entities;

namespace BookStoreApi.Application.Interfaces.Repositories
{
    public interface IBookRepository
    {
        Task AddAsync(Book book);
        Task<Book?> GetByIdAsync(Guid id);
        Task UpdateAsync(Book book);
    }
}
