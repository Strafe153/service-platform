using MassTransit;
using RabbitMQ.Client;
using Users.Api.Services;
using Users.Domain.Events;

namespace Users.Api.Configurations.Messaging;

public static class MassTransitConfiguration
{
    public static async Task ConfigureMassTransitAsync(
        this IServiceCollection services,
        SecretsManagerService secretsManager)
    {
        services.AddMassTransit(config =>
        {
            config.SetKebabCaseEndpointNameFormatter();

            config.UsingRabbitMq(async (context, cfg) =>
            {
                var options = await secretsManager.GetConfigAsync<RabbitMqOptions>(ConfigConstants.RabbitMq);

                cfg.Host(options.Host, options.Port, "/", c =>
                {
                   c.Username(options.Username);
                   c.Password(options.Password); 
                });

                cfg.Message<UserCreatedEvent>(c => c.SetEntityName(RabbitMqConstants.UserExchange));
                cfg.Publish<UserCreatedEvent>(c => c.ExchangeType = ExchangeType.Direct);

                cfg.Message<UserDeletedEvent>(c => c.SetEntityName(RabbitMqConstants.UserExchange));
                cfg.Publish<UserDeletedEvent>(c => c.ExchangeType = ExchangeType.Direct);

                cfg.ConfigureEndpoints(context);
            });
        });
    }
}
