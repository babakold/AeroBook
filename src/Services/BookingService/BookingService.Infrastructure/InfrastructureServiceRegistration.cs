using BookingService.Application.Interfaces.Persistence.ReadModels;
using BookingService.Infrastructure.Configuration;
using BookingService.Infrastructure.Persistence.Mongo.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;
using MongoDB.Bson;
using BookingService.Application.Interfaces.Persistence;
using BookingService.Infrastructure.Data;
using BookingService.Infrastructure.Persistence.EfCore;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using BookingService.Infrastructure.Persistence.Mongo.Indexes;
using BookingService.Infrastructure.External.Payment;
using BookingService.Application.Interfaces.External.Payment;
using MassTransit;
using BookingService.Infrastructure.Messaging.Consumers;

namespace BookingService.Infrastructure;

public static class InfrastructureServiceRegistration
{

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

        services.AddDbContext<BookingDbContext>(o =>
            o.UseSqlServer(configuration.GetConnectionString("BookingDb"))); // or UseNpgsql / UseMySql

        services.AddMassTransit(x =>
        {
            x.AddConsumer<PaymentSucceededConsumer>();
            x.AddConsumer<PaymentFailedConsumer>();
            x.UsingRabbitMq((ctx, cfg) =>
            {
                cfg.Host("localhost", "/", h => { h.Username("guest"); h.Password("guest"); });
                cfg.ConfigureEndpoints(ctx);
            });
        });

        services.AddHttpClient<IFlightServiceClient, FlightServiceClient>(client =>
        {
            client.BaseAddress = new Uri("https://localhost:7247");
        });

        services.AddPaymentsClient(configuration);

        services.Configure<MongoOptions>(configuration.GetSection("Mongo"));

        services.AddMongoReadModels(configuration);

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<BookingDbContext>());

        services.AddScoped<IReservationRepository, ReservationRepository>();


        return services;
    }

    public static IServiceCollection AddMongoReadModels(this IServiceCollection services, IConfiguration cfg)
    {
        var conn = cfg["Mongo:ConnectionString"] ?? "mongodb://localhost:27017";
        var databaseName = cfg["Mongo:Database"] ?? "booking";

        services.AddSingleton<IMongoClient>(_ => new MongoClient(conn));
        services.AddSingleton<IMongoDatabase>(sp =>
            sp.GetRequiredService<IMongoClient>().GetDatabase(databaseName));

        // Add Mongo indexes
        services.AddHostedService<FlightSearchIndexesHostedService>();

        services.AddSingleton<ISearchResultRepository, SearchResultMongoRepository>();
        services.AddScoped<IFlightSearchReadRepository, FlightSearchReadRepository>();
        return services;
    }

    public static IServiceCollection AddPaymentsClient(this IServiceCollection services, IConfiguration cfg)
    {
        var baseUrl = cfg["Services:Payment:BaseUrl"] ?? "http://localhost:5000";
        services.AddHttpClient<IPaymentServiceClient, PaymentServiceClient>(c => c.BaseAddress = new Uri(baseUrl));
        return services;
    }
}
