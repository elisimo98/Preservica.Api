using Preservica.Application.Models;
using Preservica.Domain.Entities;
using Preservica.Domain.ValueObjects;
using Preservica.Infrastructure.Models;

namespace Preservica.Application.Mappers
{
    public static class CustomerEntityMapper
    {
        public static Customer ToDomain(this CustomerEntity dto)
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
                dto.CountryCode);

            return new Customer(
                dto.Id,
                dto.Name,
                phoneNumber,
                email,
                address);
        }
    }
}
