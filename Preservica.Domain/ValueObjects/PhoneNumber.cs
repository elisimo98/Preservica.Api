using System.Text.RegularExpressions;

namespace Preservica.Domain.ValueObjects
{
    public sealed record PhoneNumber
    {
        private static readonly Regex PhoneNumberRegex = new Regex(
            @"^\+?[1-9]\d{1,14}$",
            RegexOptions.Compiled);

        public string Value { get; init; }

        public PhoneNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Phone number cannot be empty.", nameof(value));

            var trimmedValue = value.Trim();

            if (!PhoneNumberRegex.IsMatch(trimmedValue))
                throw new ArgumentException($"Invalid phone number '{value}'. Must be in E.164 format.", nameof(value));

            Value = trimmedValue;
        }
    }
}
