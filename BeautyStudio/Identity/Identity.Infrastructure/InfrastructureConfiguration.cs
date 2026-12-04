namespace Identity.Infrastructure
{
    using Identity.Application.Common;
    using Identity.Application.Users;
    using Identity.Domain.Factories.User;
    using Identity.Infrastructure.InitialData;
    using Identity.Infrastructure.Persistence;
    using Identity.Infrastructure.Persistence.Repositories;
    using Identity.Infrastructure.Services;
    using MassTransit;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    public static class InfrastructureConfiguration
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<IdentityDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("Default")));

            services.AddScoped<IIdentityDbContext>(sp => sp.GetRequiredService<IdentityDbContext>());
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserFactory, UserFactory>(); 
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<ITokenGenerator>(sp =>
                new JwtTokenGenerator(
                    configuration["Jwt:Secret"]!,
                    configuration["Jwt:Issuer"]!,
                    configuration["Jwt:Audience"]!));

            services.AddScoped<IdentityService>();
            services.AddScoped<IIdentity>(sp => sp.GetRequiredService<IdentityService>());

            services.AddMassTransit(x =>
            {
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(
                        configuration["RabbitMq:Host"] ?? "rabbitmq",
                        h =>
                        {
                            h.Username(configuration["RabbitMq:Username"] ?? "guest");
                            h.Password(configuration["RabbitMq:Password"] ?? "guest");
                        });
                });
            });

            services.AddScoped<IEventBus, MassTransitEventBus>();

            services.AddScoped<DatabaseInitializer>();

            return services;
        }
    }
}
