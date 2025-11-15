using Preservica.Application.Models;
using Preservica.Domain.Entities;
using Preservica.Infrastructure.Models;

namespace Preservica.Application.Mappers
{
    public static class CustomerMapper
    {
        public static CustomerDto ToDto(this Customer domain)
        {
            ArgumentNullException.ThrowIfNull(domain);

            return new CustomerDto
            {
                Id = domain.Id,
                Name = domain.Name,
                PhoneNumber = domain.PhoneNumber.Value,
                Email = domain.Email.Value,
                HouseNumber = domain.Address.HouseNumber,
                AddressLine1 = domain.Address.AddressLine1,
                AddressLine2 = domain.Address.AddressLine2,
                AddressLine3 = domain.Address.AddressLine3,
                City = domain.Address.City,
                County = domain.Address.County,
                PostalCode = domain.Address.PostalCode.Value,
                CountryCode = domain.Address.Country.Value
            };
        }

        public static CustomerEntity ToEntity(this Customer domain)
        {
            ArgumentNullException.ThrowIfNull(domain);

            return new CustomerEntity
            {
                Id = domain.Id,
                Name = domain.Name,
                PhoneNumber = domain.PhoneNumber.Value,
                Email = domain.Email.Value,
                HouseNumber = domain.Address.HouseNumber,
                AddressLine1 = domain.Address.AddressLine1,
                AddressLine2 = domain.Address.AddressLine2,
                AddressLine3 = domain.Address.AddressLine3,
                City = domain.Address.City,
                County = domain.Address.County,
                PostalCode = domain.Address.PostalCode.Value,
                CountryCode = domain.Address.Country.Value
            };
        }

    }
}
