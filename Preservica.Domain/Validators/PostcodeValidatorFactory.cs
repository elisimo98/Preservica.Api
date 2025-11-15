using Preservica.Domain.Interfaces;

namespace Preservica.Domain.Validators
{
    public static class PostcodeValidatorFactory
    {
        /// <summary>
        /// Returns a postcode validator based on country code.
        /// </summary>
        /// <param name="countryCode">A two-letter country code that specifies the country for which to obtain a postcode validator.
        /// case-insensitive.</param>
        /// <returns>An implementation of <see cref="IPostcodeValidator"/> for the specified country.</returns>
        /// <exception cref="NotSupportedException">Thrown if no postcode validator is available for the specified <paramref name="countryCode"/>.</exception>
        public static IPostcodeValidator ForCountry(string countryCode)
        {
            return countryCode.ToUpperInvariant() switch
            {
                "UK" or "GB" => new UkPostcodeValidator(),
                "US" => new UsZipCodeValidator(),
                _ => throw new NotSupportedException($"No postcode validator for country '{countryCode}'")
            };
        }
    }
}
