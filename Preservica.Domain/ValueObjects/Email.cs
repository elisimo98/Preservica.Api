namespace Preservica.Domain.ValueObjects
{
    public sealed record Email
    {
        public string Value { get; init; }

        public Email(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Email cannot be empty.", nameof(value));

            if (!value.Contains('@'))
                throw new ArgumentException("Invalid email format.", nameof(value));

            Value = value;
        }
    }
}
