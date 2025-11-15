using Microsoft.Extensions.Logging;
using Moq;
using Preservica.Application.Models;
using Preservica.Application.Services;
using Preservica.Infrastructure.Interfaces;
using Preservica.Infrastructure.Models;

namespace Preservica.Api.Tests.Services
{
    public class CustomerServiceTests
    {
        [Fact]
        public async Task GetByIdAsync_ValidId_ShouldReturnCustomer()
        {
            // Arrange 
            var customerEntity = new CustomerEntity { 
                Id = 1, 
                Name = "John Doe", 
                PhoneNumber = "123456",
                Email = "test@email.com",
                HouseNumber = "10",
                AddressLine1 = "Main St",
                City = "Anytown",
                County = "Anycounty",
                PostalCode = "LE10 4RR",
                CountryCode = "GB"
            };

            var repository = new Mock<ICustomerRepository>();
            repository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(customerEntity)
                .Verifiable();

            var logger = new Mock<ILogger<CustomerService>>();
            var service = new CustomerService(repository.Object, logger.Object);

            // Act
            var result = await service.GetByIdAsync(1);

            // Assert
            repository.Verify(r => r.GetByIdAsync(1), Times.Once);
            Assert.NotNull(result);
            Assert.Equal(1, result!.Id);
            Assert.Equal("John Doe", result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_InValidId_ShouldThrowException()
        {
            // Arrange 
            var repository = new Mock<ICustomerRepository>();
            var logger = new Mock<ILogger<CustomerService>>();
            var service = new CustomerService(repository.Object, logger.Object);

            // Act/Assert
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetByIdAsync(-1));
        }

        [Fact]
        public async Task GetByIdAsync_CustomerNotFound_ShouldReturnNull()
        {
            // Arrange 
            CustomerEntity? customerEntity = null;
            var repository = new Mock<ICustomerRepository>();
            repository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(customerEntity)
                .Verifiable();

            var logger = new Mock<ILogger<CustomerService>>();
            var service = new CustomerService(repository.Object, logger.Object);

            // Act
            var result = await service.GetByIdAsync(1);

            // Assert
            repository.Verify(r => r.GetByIdAsync(1), Times.Once);
            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateAsync_CustomerDoesNotExists_ShouldReturnNull()
        {
            // Arrange 
            CustomerEntity? customerEntity = null;
            var updatedCustomer = new CustomerDto
            {
                Id = 1,
                Name = "John Doe",
                PhoneNumber = "123456",
                Email = "test@email.com",
                HouseNumber = "10",
                AddressLine1 = "Main St",
                City = "Anytown",
                County = "Anycounty",
                PostalCode = "LE10 4RR",
                CountryCode = "GB"
            };

            var repository = new Mock<ICustomerRepository>();
            repository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(customerEntity)
                .Verifiable();

            var logger = new Mock<ILogger<CustomerService>>();
            var service = new CustomerService(repository.Object, logger.Object);

            // Act
            var result = await service.UpdateAsync(1, updatedCustomer);

            // Assert
            repository.Verify(r => r.GetByIdAsync(1), Times.Once);
            repository.Verify(r => r.UpdateAsync(It.IsAny<CustomerEntity>()), Times.Never);
            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateAsync_CustomerExists_ShouldUpdateCustomer()
        {
            // Arrange 
            var customerEntity = new CustomerEntity()
            {
                Id = 1,
                Name = "John Doe",
                PhoneNumber = "123456",
                Email = "test@email.com",
                HouseNumber = "10",
                AddressLine1 = "Main St",
                City = "Anytown",
                County = "Anycounty",
                PostalCode = "LE10 4RR",
                CountryCode = "GB"
            };

            var updatedCustomer = new CustomerDto
            {
                Id = 1,
                Name = "John Doe 2",
                PhoneNumber = "123456",
                Email = "test@email.com",
                HouseNumber = "10",
                AddressLine1 = "Main St",
                City = "Anytown",
                County = "Anycounty",
                PostalCode = "LE10 4RR",
                CountryCode = "GB"
            };

            var repository = new Mock<ICustomerRepository>();
            repository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(customerEntity)
                .Verifiable();

            repository.Setup(r => r.UpdateAsync(It.IsAny<CustomerEntity>()))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var logger = new Mock<ILogger<CustomerService>>();
            var service = new CustomerService(repository.Object, logger.Object);

            // Act
            var result = await service.UpdateAsync(1, updatedCustomer);

            // Assert
            repository.Verify(r => r.GetByIdAsync(1), Times.Once);
            repository.Verify(r => r.UpdateAsync(customerEntity), Times.Once);
            Assert.NotNull(result);
            Assert.Equal("John Doe 2", result!.Name);
        }

        [Fact]
        public async Task GetAllAsync_NoCustomersExist_ShouldReturnEmptyList()
        {
            // Arrange
            var repository = new Mock<ICustomerRepository>();
            var logger = new Mock<ILogger<CustomerService>>();
            var service = new CustomerService(repository.Object, logger.Object);

            // Repository returns an empty list
            repository.Setup(r => r.GetAllAsync())
                      .ReturnsAsync(new List<CustomerEntity>())
                      .Verifiable();

            // Act
            var result = await service.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            repository.Verify(r => r.GetAllAsync(), Times.Once);
        }

    }
}
