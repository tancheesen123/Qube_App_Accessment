using Contracts.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Order.Core.Application.Common.Interfaces.ExternalServices;
using Order.Core.Application.Common.Interfaces.Repositories;
using Order.Core.Application.OrderService.Consumers;
using Order.Infrastructure.ExternalServices;
using Order.Infrastructure.Persistence;

namespace Order.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<OrderDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("OrderDb")));

        services.AddScoped<IOrderDbContext>(provider => provider.GetRequiredService<OrderDbContext>());

        services.AddHttpClient<IProductApiClient, ProductApiClient>(client =>
        {
            client.BaseAddress = new Uri(configuration["ServiceUrls:ProductService"]!);
        }).AddStandardResilienceHandler();

        services.AddHttpClient<IInventoryApiClient, InventoryApiClient>(client =>
        {
            client.BaseAddress = new Uri(configuration["ServiceUrls:InventoryService"]!);
        }).AddStandardResilienceHandler();

        services.AddMassTransit(x =>
        {
            x.AddConsumer<StockReservedConsumer>();
            x.AddConsumer<StockReservationFailedConsumer>();

            x.AddRequestClient<OrderCreated>(RequestTimeout.After(s: 5));

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(configuration["RabbitMq:Host"] ?? "localhost");
                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}
