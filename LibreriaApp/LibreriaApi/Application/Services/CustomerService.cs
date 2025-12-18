using BookStoreApi.Application.DTOs.Customers;
using BookStoreApi.Application.Interfaces.Repositories;
using BookStoreApi.Application.Interfaces.Services;
using LibreriaApi.Domain.Entities;

namespace BookStoreApi.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<Guid> CreateAsync(CreateCustomerRequest request)
        {
            var customer = new Customer(
                request.FirstName,
                request.LastName,
                request.Email
            );

            await _customerRepository.AddAsync(customer);
            return customer.Id;
        }

        public async Task<CustomerResponse?> GetByIdAsync(Guid id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null) return null;

            return new CustomerResponse
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email
            };
        }
    }
}
