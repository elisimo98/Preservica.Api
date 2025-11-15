using Preservica.Domain.Interfaces;
using System.Text.RegularExpressions;

namespace Preservica.Domain.Validators
{
    public class UkPostcodeValidator : IPostcodeValidator
    {
        // Full transparency. I took this regex from google. No one knows this stuff off by heart :)
        private static readonly Regex UkRegex = new Regex(
            @"^([Gg][Ii][Rr] 0[Aa]{2})|((([A-Za-z][0-9]{1,2})|(([A-Za-z][A-Ha-hJ-Yj-y][0-9]{1,2})|(([A-Za-z][0-9][A-Za-z])|([A-Za-z][A-Ha-hJ-Yj-y][0-9][A-Za-z]?)))))\s?[0-9][A-Za-z]{2}$",
            RegexOptions.Compiled);

        public bool IsValid(string postcode)
        {
            if (string.IsNullOrWhiteSpace(postcode))
                return false;

            return UkRegex.IsMatch(postcode.Trim().ToUpperInvariant());
        }
    }
}
