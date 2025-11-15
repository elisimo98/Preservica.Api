namespace Preservica.Domain.ValueObjects
{
    public sealed record Country
    {
        private static readonly HashSet<string> ValidCountryCodes = new()
        {
            "UK", "GB", "US", "CA", "DE", "FR", "AU"
        };

        public string Value { get; }

        public Country(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Country code cannot be empty.", nameof(code));

            Value = code.Trim().ToUpperInvariant();

            if (!ValidCountryCodes.Contains(Value))
                throw new ArgumentException($"Unknown country code: {code}", nameof(code));
        }
    }
}
