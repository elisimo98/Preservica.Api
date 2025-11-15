using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Preservica.Api.Validators;
using Preservica.Application.Interfaces;
using Preservica.Application.Models;
using Preservica.Application.Services;
using Preservica.Infrastructure;
using Preservica.Infrastructure.Interfaces;
using Preservica.Infrastructure.Repositories;

namespace Preservica.Domain.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            // todo: Setup application services
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IValidator<CustomerDto>, CustomerDtoValidator>();

            // Setup data services
            services.AddDbContext<AppDbContext>(options 
                => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<ICustomerRepository, CustomerRepository>();

            return services;
        }
    }
}
