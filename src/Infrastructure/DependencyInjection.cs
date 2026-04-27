using Application.Contracts;
using Infrastructure.Implementation;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Register DbContext with the connection string from configuration
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

            // Register concrete repository implementations with their interfaces
            // services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<DbInitializer>();
            services.AddScoped<IActivityRepository, ActivityRepository>();


            return services;
        }
    }
}
