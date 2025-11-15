using Preservica.Domain.ValueObjects;

namespace Preservica.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string Name { get; private set; }
        public PhoneNumber PhoneNumber { get; private set; }
        public Email Email { get; private set; }
        public Address Address { get; private set; }

        public Customer(
            int id,
            string name,
            PhoneNumber phoneNumber,
            Email email,
            Address address): base(id)
        {
            if (string.IsNullOrWhiteSpace(name)) 
                throw new ArgumentException("Name cannot be empty", nameof(name));

            ArgumentNullException.ThrowIfNull(phoneNumber, nameof(phoneNumber));
            ArgumentNullException.ThrowIfNull(email, nameof(email));
            ArgumentNullException.ThrowIfNull(address, nameof(address));

            Name = name;
            PhoneNumber = phoneNumber;
            Email = email;
            Address = address;
        }

        // Here are just some examples of methods that would live inside of the aggregate root (Customer).
        // These are not in use right now, just for show :)
        public void ChangeEmail(Email newEmail)
        {
            ArgumentNullException.ThrowIfNull(newEmail, nameof(newEmail));
            Email = newEmail;
        }

        public void ChangeAddress(Address newAddress)
        {
            ArgumentNullException.ThrowIfNull(newAddress, nameof(newAddress));
            Address = newAddress;
        }

        public void ChangePhoneNumber(PhoneNumber newPhoneNumber)
        {
            ArgumentNullException.ThrowIfNull(newPhoneNumber, nameof(newPhoneNumber));
            PhoneNumber = newPhoneNumber;
        }
    }
}
