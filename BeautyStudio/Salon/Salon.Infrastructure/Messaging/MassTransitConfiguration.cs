namespace Salon.Infrastructure.Messaging
{
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    using MassTransit;
    using Salon.Infrastructure.Messaging.Consumers;

    public static class MassTransitConfiguration
    {
        public static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMassTransit(x =>
            {
                // Регистрираме consumer-а
                x.AddConsumer<UserRegisteredEventHandler>();

                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(configuration["RabbitMq:Host"] ?? "rabbitmq", h =>
                    {
                        h.Username(configuration["RabbitMq:Username"] ?? "guest");
                        h.Password(configuration["RabbitMq:Password"] ?? "guest");
                    });

                    // configure the endpoint for UserRegisteredEvent
                    cfg.ReceiveEndpoint("salon-user-registered", e =>
                    {
                        e.ConfigureConsumer<UserRegisteredEventHandler>(context);
                    });
                });
            });

            return services;
        }
    }
}
