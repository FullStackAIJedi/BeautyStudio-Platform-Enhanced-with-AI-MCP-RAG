namespace Salon.Infrastructure
{
    using MassTransit;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    using Salon.Application.Admin;
    using Salon.Application.Appointments;
    using Salon.Application.Categories;
    using Salon.Application.Clients;
    using Salon.Application.Employees;
    using Salon.Application.Locations;
    using Salon.Application.Portfolio;
    using Salon.Application.Services;
    using Salon.Application.Votes;

    using Salon.Domain.Factories.Appointments;
    using Salon.Domain.Factories.Categories;
    using Salon.Domain.Factories.Locations;
    using Salon.Domain.Factories.Portfolio;
    using Salon.Domain.Factories.Services;
    using Salon.Domain.Factories.Votes;

    using Salon.Infrastructure.Messaging.Consumers;

    using Salon.Infrastructure.Persistence;
    using Salon.Infrastructure.Persistence.Common;
    using Salon.Infrastructure.Persistence.InitialData;
    using Salon.Infrastructure.Persistence.Repositories;
    using Salon.Infrastructure.Persistence.Repositories.Salon.Infrastructure.Persistence.Repositories;

    using Salon.Infrastructure.Services;

    using SharedKernel.Abstractions.Messaging;

    public static class InfrastructureConfiguration
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        { 
            services.AddDbContext<SalonDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("Default")));

            services.AddScoped<ISalonDbContext>(sp => sp.GetRequiredService<SalonDbContext>());

            services.AddMassTransit(x =>
            {
                // Consumer-и,  
                x.AddConsumer<UserRegisteredEventHandler>();
                x.AddConsumer<EmployeeRegisteredEventHandler>();

                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(
                        configuration["RabbitMq:Host"] ?? "rabbitmq",
                        h =>
                        {
                            h.Username(configuration["RabbitMq:Username"] ?? "guest");
                            h.Password(configuration["RabbitMq:Password"] ?? "guest");
                        }); 

                    cfg.ReceiveEndpoint("salon-user-registered", e =>
                    {
                        e.ConfigureConsumer<UserRegisteredEventHandler>(context);
                    });

                    cfg.ReceiveEndpoint("salon-employee-registered", e =>
                    {
                        e.ConfigureConsumer<EmployeeRegisteredEventHandler>(context);
                    });
                });
            });
            services.AddScoped<IEventBus, MassTransitEventBus>();
            services.AddScoped<IServiceRepository, ServiceRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            services.AddScoped<IPortfolioRepository, PortfolioRepository>();
            services.AddScoped<IClientRepository, ClientRepository>(); 
            services.AddScoped<IReportsRepository, ReportsRepository>();
            services.AddScoped<IRoleRulesRepository, RoleRulesRepository>();
            services.AddScoped<ILocationRepository, LocationRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();

            services.AddScoped<IServiceFactory, ServiceFactory>();
            services.AddScoped<IPortfolioItemFactory, PortfolioItemFactory>();
            services.AddScoped<ILocationFactory, LocationFactory>();
            services.AddScoped<ILocationServiceFactory, LocationServiceFactory>();
            services.AddScoped<IAppointmentFactory, AppointmentFactory>();
            services.AddScoped<ICategoryFactory, CategoryFactory>();
            services.AddTransient<IVoteFactory, VoteFactory>();
            services.AddScoped<IVoteRepository, VoteRepository>();

            services.AddScoped<IInitialData, RoleRulesInitialData>();
            services.AddScoped<IInitializer, DatabaseInitializer>();

            return services;
        }
    }
}
