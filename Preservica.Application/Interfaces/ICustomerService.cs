using Preservica.Application.Models;

namespace Preservica.Application.Interfaces
{
    public interface ICustomerService
    {
        /// <summary>
        /// Retrieves a customer entity by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the customer to retrieve.</param>
        /// <returns>The found customer of type <see cref="CustomerDto"/>.</returns>
        Task<CustomerDto?> GetByIdAsync(int id);

        /// <summary>
        /// Retrieves all customers.
        /// </summary>
        /// <returns>A collection of found customer of type <see cref="CustomerDto"/>.</returns>
        Task<IReadOnlyList<CustomerDto>> GetAllAsync();

        /// <summary>
        /// Adds a new customer.
        /// </summary>
        /// <param name="customer">The customer entity to add of type <see cref="CustomerDto"/>.</param>
        /// <returns>New identifier</returns>
        Task<CustomerDto> CreateAsync(CustomerDto customer);

        /// <summary>
        /// Updates an existing customer.
        /// </summary>
        /// <param name="customer">The customer entity to add of type <see cref="CustomerDto"/>.</param>
        /// <returns></returns>
        Task<CustomerDto?> UpdateAsync(int id, CustomerDto customer);

        /// <summary>
        /// Deletes an existing customer.
        /// </summary>
        /// <param name="id">The unique identifier of the customer to retrieve.</param>
        /// <returns></returns>
        Task DeleteAsync(int id);
    }
}
