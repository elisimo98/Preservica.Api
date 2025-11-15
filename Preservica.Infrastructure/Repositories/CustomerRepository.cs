using Microsoft.EntityFrameworkCore;
using Preservica.Infrastructure.Interfaces;
using Preservica.Infrastructure.Models;

namespace Preservica.Infrastructure.Repositories
{
    /// <inheritdoc/>
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext context;

        public CustomerRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<int> AddAsync(CustomerEntity customer)
        {
            ArgumentNullException.ThrowIfNull(customer);

            await context.Customers.AddAsync(customer);
            await context.SaveChangesAsync();

            return customer.Id;
        }

        public async Task DeleteAsync(int id)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(id, 0);

            var customer = await context.Customers.FindAsync(id);

            if (customer != null)
            {
                context.Customers.Remove(customer);
            }

            await context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CustomerEntity>> GetAllAsync()
        {
            return await context.Customers.ToListAsync();
        }

        public async Task<CustomerEntity?> GetByIdAsync(int id)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(id, 0);
            return await context.Customers.FindAsync(id);
        }

        public async Task UpdateAsync(CustomerEntity customer)
        {
            ArgumentNullException.ThrowIfNull(customer);

            context.Customers.Update(customer);
            await context.SaveChangesAsync();
        }
    }
}
