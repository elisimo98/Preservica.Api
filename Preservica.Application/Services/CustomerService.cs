using Microsoft.Extensions.Logging;
using Preservica.Application.Interfaces;
using Preservica.Application.Mappers;
using Preservica.Application.Models;
using Preservica.Infrastructure.Interfaces;
using Preservica.Infrastructure.Models;

namespace Preservica.Application.Services
{
    /// <inheritdoc/>
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository customerRepository;
        private readonly ILogger<CustomerService> logger;

        public CustomerService(ICustomerRepository repository, ILogger<CustomerService> logger)
        {
            this.customerRepository = repository;
            this.logger = logger;
        }

        public async Task<CustomerDto?> GetByIdAsync(int id)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(id, nameof(id));

            logger.LogDebug("Fetching Customer with Id {CustomerId}", id);
            CustomerEntity? customerEntity = await customerRepository.GetByIdAsync(id);
            if (customerEntity == null)
            {
                logger.LogDebug("Customer with Id {CustomerId} not found", id);
                return null;
            }

            var customerDomain = customerEntity.ToDomain();
            var customerDto = customerDomain.ToDto();

            logger.LogDebug("Fetched Customer {Customer}", customerDto.ToString());

            return customerDto;
        }

        public async Task<IReadOnlyList<CustomerDto>> GetAllAsync()
        {
            logger.LogDebug("Fetching All Customers");
            var customerEntities = await customerRepository.GetAllAsync();

            var customerDtos =  customerEntities
                .Select(e => e.ToDomain())
                .Select(d => d.ToDto())
                .ToList();

            logger.LogDebug("Fetched {Count} Customers", customerDtos.Count);

            return customerDtos;
        }

        public async Task<CustomerDto> CreateAsync(CustomerDto customerDto)
        {
            ArgumentNullException.ThrowIfNull(customerDto, nameof(customerDto));

            var customerDomain = customerDto.ToDomain();
            var customerEntity = customerDomain.ToEntity();

            logger.LogDebug("Creating Customer {CustomerName}", customerDto.Name);
            var newId = await customerRepository.AddAsync(customerEntity);

            logger.LogDebug("Created Customer with Id {CustomerId}", newId);
            customerDto.Id = newId;
            return customerDto;
        }

        public async Task DeleteAsync(int id) 
        {
            ArgumentOutOfRangeException.ThrowIfNegative(id, nameof(id));

            logger.LogDebug("Deleting Customer {CustomerId}", id);
            await customerRepository.DeleteAsync(id);

            logger.LogDebug("Deleted Customer with Id {CustomerId}", id);
        }

        public async Task<CustomerDto?> UpdateAsync(int id, CustomerDto customerDto)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(id, nameof(id));
            ArgumentNullException.ThrowIfNull(customerDto, nameof(customerDto));

            logger.LogDebug("Fetching Customer with Id {CustomerId}", id);
            var customerEntity = await customerRepository.GetByIdAsync(id);
            if (customerEntity == null) 
                return null;

            logger.LogDebug("Fetched Customer {Customer}", customerDto.ToString());

            var customerDomain = customerDto.ToDomain();

            customerEntity.Name = customerDomain.Name;
            customerEntity.PhoneNumber = customerDomain.PhoneNumber.Value;
            customerEntity.Email = customerDomain.Email.Value;
            customerEntity.HouseNumber = customerDomain.Address.HouseNumber;
            customerEntity.AddressLine1 = customerDomain.Address.AddressLine1;
            customerEntity.AddressLine2 = customerDomain.Address.AddressLine2;
            customerEntity.AddressLine3 = customerDomain.Address.AddressLine3;
            customerEntity.City = customerDomain.Address.City;
            customerEntity.County = customerDomain.Address.County;
            customerEntity.PostalCode = customerDomain.Address.PostalCode.Value;
            customerEntity.CountryCode = customerDomain.Address.Country.Value;

            logger.LogDebug("Updating Customer with Id {CustomerId}", id);
            await customerRepository.UpdateAsync(customerEntity);
            logger.LogDebug("Updating Customer {CustomerId} details {@Customer}", id, customerDto.ToString());

            customerDomain.Id = customerEntity.Id;
            return customerDomain.ToDto();
        }
    }
}
