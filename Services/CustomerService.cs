using MovieStoreApi.DTOs;
using MovieStoreApi.Models;
using MovieStoreApi.Repositories;

namespace MovieStoreApi.Services
{
    public class CustomerService : ICrudService<CustomerDto, CustomerInsertDto, CustomerUpdateDto>
    {
        private readonly IRepository<Customer> _customerRepository;

        public CustomerService(IRepository<Customer> customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<IEnumerable<CustomerDto>> Get()
        {
            var customers = await _customerRepository.Get();
            return customers.Select(c => new CustomerDto
            {
                CustomerId = c.CustomerId,
                FullName = c.FullName,
                Email = c.Email,
                Phone = c.Phone
            });
        }

        public async Task<CustomerDto?> GetById(int id)
        {
            var customer = await _customerRepository.GetById(id);
            if (customer == null) return null;

            return new CustomerDto
            {
                CustomerId = customer.CustomerId,
                FullName = customer.FullName,
                Email = customer.Email,
                Phone = customer.Phone
            };
        }

        public async Task<CustomerDto> Add(CustomerInsertDto insertDto)
        {
            var customer = new Customer
            {
                FullName = insertDto.FullName.Trim(),
                Email = insertDto.Email.Trim(),
                Phone = insertDto.Phone?.Trim()
            };

            await _customerRepository.Add(customer);
            await _customerRepository.Save();

            return new CustomerDto
            {
                CustomerId = customer.CustomerId,
                FullName = customer.FullName,
                Email = customer.Email,
                Phone = customer.Phone
            };
        }

        public async Task<CustomerDto?> Update(int id, CustomerUpdateDto updateDto)
        {
            var customer = await _customerRepository.GetById(id);
            if (customer == null) return null;

            customer.FullName = updateDto.FullName.Trim();
            customer.Email = updateDto.Email.Trim();
            customer.Phone = updateDto.Phone?.Trim();

            _customerRepository.Update(customer);
            await _customerRepository.Save();

            return new CustomerDto
            {
                CustomerId = customer.CustomerId,
                FullName = customer.FullName,
                Email = customer.Email,
                Phone = customer.Phone
            };
        }

        public async Task<CustomerDto?> Delete(int id)
        {
            var customer = await _customerRepository.GetById(id);
            if (customer == null) return null;

            var dto = new CustomerDto
            {
                CustomerId = customer.CustomerId,
                FullName = customer.FullName,
                Email = customer.Email,
                Phone = customer.Phone
            };

            _customerRepository.Delete(customer);
            await _customerRepository.Save();

            return dto;
        }
    }
}
