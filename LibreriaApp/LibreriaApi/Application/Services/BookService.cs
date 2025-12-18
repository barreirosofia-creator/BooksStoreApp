using BookStoreApi.Application.DTOs.Books;
using BookStoreApi.Application.Interfaces.Repositories;
using BookStoreApi.Application.Interfaces.Services;
using LibreriaApi.Domain.Entities;

namespace BookStoreApi.Application.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<Guid> CreateAsync(CreateBookRequest request)
        {
            var book = new Book(
                request.Title,
                request.Author,
                request.Price,
                request.Stock
            );

            await _bookRepository.AddAsync(book);
            return book.Id;
        }

        public async Task<BookResponse?> GetByIdAsync(Guid id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null) return null;

            return new BookResponse
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Price = book.Price,
                Stock = book.Stock
            };
        }
    }
}
