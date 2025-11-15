using Microsoft.EntityFrameworkCore;
using Preservica.Infrastructure.Models;

namespace Preservica.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<CustomerEntity> Customers => Set<CustomerEntity>();
    }
}
