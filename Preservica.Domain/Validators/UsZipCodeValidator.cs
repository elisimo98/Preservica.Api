using Preservica.Domain.Interfaces;
using System.Text.RegularExpressions;

namespace Preservica.Domain.Validators
{
    public class UsZipCodeValidator : IPostcodeValidator
    {
        private static readonly Regex UsRegex = new Regex(
            @"^\d{5}(-\d{4})?$",
            RegexOptions.Compiled);

        public bool IsValid(string postcode)
        {
            if (string.IsNullOrWhiteSpace(postcode))
                return false;

            return UsRegex.IsMatch(postcode.Trim());
        }
    }

}
