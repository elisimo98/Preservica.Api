using Preservica.Infrastructure.Models;

namespace Preservica.Infrastructure.Interfaces
{
    public interface ICustomerRepository
    {
        /// <summary>
        /// Retrieves a customer entity by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the customer to retrieve.</param>
        /// <returns>The found customer of type <see cref="CustomerEntity"/>.</returns>
        Task<CustomerEntity?> GetByIdAsync(int id);

        /// <summary>
        /// Retrieves all customer entities from the data store.
        /// </summary>
        /// <returns>A collection of found customer of type <see cref="CustomerEntity"/>.</returns>
        Task<IEnumerable<CustomerEntity>> GetAllAsync();

        /// <summary>
        /// Adds a new customer to the data store.
        /// </summary>
        /// <param name="customer">The customer entity to add of type <see cref="CustomerEntity"/>.</param>
        /// <returns>New identifier</returns>
        Task<int> AddAsync(CustomerEntity customer);

        /// <summary>
        /// Updates an existing customer to the data store.
        /// </summary>
        /// <param name="customer">The customer entity to add of type <see cref="CustomerEntity"/>.</param>
        /// <returns></returns>
        Task UpdateAsync(CustomerEntity customer);

        /// <summary>
        /// Deletes an existing customer from the data store.
        /// </summary>
        /// <param name="id">The unique identifier of the customer to retrieve.</param>
        /// <returns></returns>
        Task DeleteAsync(int id);
    }
}
