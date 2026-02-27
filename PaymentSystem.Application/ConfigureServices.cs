using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PaymentSystem.Application.Common.Behaviors;
using System.Reflection;
using Microsoft.IdentityModel.Tokens;

namespace PaymentSystem.Application
{
    public static class ConfigureServices
    {
        public static void AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            // Register MediatR
            services.AddMediatR(cfg => {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            });


            // Authentication
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(jwtOptions =>
                {
                    jwtOptions.TokenValidationParameters.ValidateIssuer = false;
                    jwtOptions.TokenValidationParameters.ValidateAudience = false;
                    jwtOptions.TokenValidationParameters.ValidateLifetime = true;
                    jwtOptions.TokenValidationParameters.IssuerSigningKey = new SymmetricSecurityKey(
                        System.Text.Encoding.UTF8.GetBytes(configuration["JwtToken:SecretKey"]!));
                });

            // Use Scrutor to scan and register services
            services.Scan(scan => scan
                .FromAssemblies(Assembly.GetExecutingAssembly())
                .AddClasses() // Automatically register all classes
                .AsMatchingInterface() // Register as implemented interfaces
                .WithTransientLifetime()); // Set the lifetime to scoped
        }
    }
}
