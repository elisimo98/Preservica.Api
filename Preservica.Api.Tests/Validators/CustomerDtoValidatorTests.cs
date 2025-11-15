using Preservica.Api.Validators;
using Preservica.Application.Models;

namespace Preservica.Api.Tests.Validators
{
    public class CustomerDtoValidatorTests
    {
        private readonly CustomerDtoValidator validator = new CustomerDtoValidator();

        private static CustomerDto BuildValidRequest()
        {
            return new CustomerDto
            {
                Name = "Valid Name",
                PhoneNumber = "+441234567890",
                Email = "valid@example.com",
                HouseNumber = "1",
                AddressLine1 = "Line 1",
                City = "City",
                County = "County",
                PostalCode = "POST1",
                CountryCode = "GB",
                AddressLine2 = "Line 2",
                AddressLine3 = "Line 3"
            };
        }

        [Fact]
        public void Validate_ValidRequest_ShouldReturnTrue()
        {
            // Arrange 
            var request = BuildValidRequest();

            // Act
            var result = validator.Validate(request);

            // Assert
            Assert.True(result.IsValid);
        }

        [Fact]
        public void Validate_EmptyName_ShouldReturnFalse()
        {
            // Arrange
            var request = BuildValidRequest();
            request.Name = string.Empty;

            // Act
            var result = validator.Validate(request);

            // Assert
            Assert.False(result.IsValid);
        }

        [Theory]
        [InlineData("")]
        [InlineData(".~@!?")]
        [InlineData("abcd")]
        public void Validate_InvalidPhone_ShouldReturnFalse(string invalidPhone)
        {
            // Arrange
            var request = BuildValidRequest();
            request.PhoneNumber = invalidPhone;

            // Act
            var result = validator.Validate(request);

            // Assert
            Assert.False(result.IsValid);
        }

        [Theory]
        [InlineData("not-an-email")]
        [InlineData("")]
        public void Validate_InvalidEmail_ShouldReturnFalse(string invalidEmail)
        {
            // Arrange
            var request = BuildValidRequest();
            request.Email = invalidEmail;

            // Act
            var result = validator.Validate(request);

            // Assert
            Assert.False(result.IsValid);
        }

        [Fact]
        public void Validate_CountryCodeLengthIsNotTwo_ShouldReturnFalse()
        {
            // Arrange
            var request = BuildValidRequest();
            request.CountryCode = "G";

            // Act
            var result = validator.Validate(request);

            // Assert
            Assert.False(result.IsValid);
        }

        [Fact]
        public void Validate_AddressLine2AndLine3AreTooLong_ShouldReturnFalse()
        {
            // Arrange
            var request = BuildValidRequest();
            var longString = new string('A', 101);
            request.AddressLine2 = longString;
            request.AddressLine3 = longString;

            // Act
            var result = validator.Validate(request);

            // Assert
            Assert.False(result.IsValid);
        }
    }
}
