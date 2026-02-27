using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PaymentSystem.Infrastructure.EntityFrameWork.DbContexts;
using System.Reflection;

namespace PaymentSystem.Infrastructure
{
    public static class ConfigureServices
    {
        public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<PaymentSystemDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                    x => x.MigrationsAssembly((typeof(IPaymentSystemDbContext).Assembly.FullName))
                )
            );

            // Use Scrutor to scan and register services
            services.Scan(scan => scan
                .FromAssemblies(Assembly.GetExecutingAssembly())
                .AddClasses() // Automatically register all classes
                .AsMatchingInterface() // Register as implemented interfaces
                .WithTransientLifetime()); // Set the lifetime to scoped
        }
    }
}
