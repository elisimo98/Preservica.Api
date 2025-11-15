namespace Preservica.Domain.ValueObjects
{
    public sealed record Address
    {
        public string HouseNumber { get; init; }
        public string AddressLine1 { get; init; }
        public string? AddressLine2 { get; init; }
        public string? AddressLine3 { get; init; }
        public PostalCode PostalCode { get; init; }
        public string City { get; init; }
        public string County { get; init; }
        public Country Country { get; init; }

        public Address(
            string houseNumber,
            string addressLine1,
            string? addressLine2,
            string? addressLine3,
            string postalCode,
            string city,
            string county,
            string countryCode)
        {
            ArgumentException.ThrowIfNullOrEmpty(houseNumber);
            ArgumentException.ThrowIfNullOrEmpty(addressLine1);
            ArgumentException.ThrowIfNullOrEmpty(postalCode);
            ArgumentException.ThrowIfNullOrEmpty(city);
            ArgumentException.ThrowIfNullOrEmpty(county);
            ArgumentException.ThrowIfNullOrEmpty(countryCode);

            HouseNumber = houseNumber;
            AddressLine1 = addressLine1;
            AddressLine2 = addressLine2;
            AddressLine3 = addressLine3;
            Country = new Country(countryCode);
            PostalCode = new PostalCode(postalCode, countryCode);
            City = city;
            County = county;
        }
    }
}
