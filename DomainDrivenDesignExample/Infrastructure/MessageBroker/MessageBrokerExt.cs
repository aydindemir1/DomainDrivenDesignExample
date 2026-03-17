using MassTransit;

namespace DomainDrivenDesignExample.API.Infrastructure.MessageBroker
{
    public static class MessageBrokerExt
    {
        public static IServiceCollection RegisterServiceBus(this IServiceCollection services,
            IConfiguration configuration)
        {


            services.AddScoped<IIntegrationEventBus, IntegrationEventBus>();
            services.AddScoped<IDomainEventMediator, DomainEventMediator>();


            services.AddMassTransit(configure =>
            {
                configure.UsingInMemory((context, cfg) => { cfg.ConfigureEndpoints(context); });
            });

            return services;
        }
    }
}
