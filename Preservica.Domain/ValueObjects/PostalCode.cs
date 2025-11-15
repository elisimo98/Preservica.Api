using Preservica.Domain.Validators;
namespace Preservica.Domain.ValueObjects
{
    public sealed record PostalCode
    {
        public string Value { get; }

        public PostalCode(string value, string countryCode)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Postcode cannot be empty.", nameof(value));

            var validator = PostcodeValidatorFactory.ForCountry(countryCode);

            if (!validator.IsValid(value))
                throw new ArgumentException($"Invalid postcode '{value}' for country '{countryCode}'", nameof(value));

            Value = value.Trim().ToUpperInvariant();
        }
    }
}
