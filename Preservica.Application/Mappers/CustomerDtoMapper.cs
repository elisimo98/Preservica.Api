using Preservica.Application.Models;
using Preservica.Domain.Entities;
using Preservica.Domain.ValueObjects;
using Preservica.Infrastructure.Models;

namespace Preservica.Application.Mappers
{
    public static class CustomerDtoMapper
    {
        public static Customer ToDomain(this CustomerDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var email = new Email(dto.Email);
            var phoneNumber = new PhoneNumber(dto.PhoneNumber);
            var address = new Address(
                dto.HouseNumber,
                dto.AddressLine1,
                dto.AddressLine2,
                dto.AddressLine3,
                dto.PostalCode,
                dto.City,
                dto.County,
                dto.CountryCode
            );

            return new Customer(
                dto.Id,
                dto.Name,
                phoneNumber,
                email,
                address
            );
        }

        public static CustomerEntity ToEntity(this CustomerDto dto)
        {
            return new CustomerEntity
            {
                Id = dto.Id,
                Name = dto.Name,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                HouseNumber = dto.HouseNumber,
                AddressLine1 = dto.AddressLine1,
                AddressLine2 = dto.AddressLine2,
                AddressLine3 = dto.AddressLine3,
                City = dto.City,
                County = dto.County,
                PostalCode = dto.PostalCode,
                CountryCode = dto.CountryCode
            };
        }
    }
}
