using BookStoreApi.Application.DTOs.Books;

namespace BookStoreApi.Application.Interfaces.Services
{
    public interface IBookService
    {
        Task<Guid> CreateAsync(CreateBookRequest request);
        Task<BookResponse?> GetByIdAsync(Guid id);
    }
}
