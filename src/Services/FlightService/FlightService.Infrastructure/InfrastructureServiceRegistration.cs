
using FlightService.Application.Interfaces.Persistence;
using FlightService.Infrastructure.Data.Interceptors;
using FlightService.Infrastructure.External.FlightProviders;
using FlightService.Infrastructure.External.FlightProviders.Providers;
using FlightService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FlightService.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {

        services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();


        services.AddDbContext<FlightDbContext>((sp, options) => {
            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
            options.UseSqlServer(config.GetConnectionString("FlightDb"));
        });

        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<IFlightRepository, FlightRepository>();
        services.AddScoped<IFlightReservationRepository, FlightReservationRepository>();

        services.AddFlightProviders(config);

        return services;
    }

    public static IServiceCollection AddFlightProviders(this IServiceCollection services, IConfiguration config)
    {
        //services.Configure<FlightProviderOptions>(config.GetSection("FlightService"));

        services.AddHttpClient<AmadeusFlightProvider>(c => c.BaseAddress = new Uri(config["Amadeus:BaseUrl"]));

        // discover & register all IFlightProvider
        services.Scan(scan => scan
            .FromAssemblyOf<AmadeusFlightProvider>()
            .AddClasses(classes => classes.AssignableTo<IFlightProvider>())
            .AsImplementedInterfaces()
            .WithTransientLifetime());

        services.AddScoped<IFlightProviderResolver, FlightProviderResolver>();


        return services;
    }

}
