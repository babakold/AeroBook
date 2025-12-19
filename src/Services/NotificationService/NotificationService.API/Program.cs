using MassTransit;
using Microsoft.EntityFrameworkCore;
using NotificationService.API.Consumers;
using NotificationService.API.Data;
using NotificationService.API.Services;
using NotificationService.API.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<NotifyDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("NotifyDb")));

builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();

// MassTransit + RabbitMQ
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ReservationHeldConsumer>();
    x.AddConsumer<PaymentSucceededConsumer>();
    x.AddConsumer<PaymentFailedConsumer>();

    x.UsingRabbitMq((ctx, cfg) =>
    {
        var rmq = builder.Configuration.GetSection("RabbitMQ");
        cfg.Host(rmq["Host"] ?? "localhost", "/", h =>
        {
            h.Username(rmq["User"] ?? "guest");
            h.Password(rmq["Pass"] ?? "guest");
        });

        // retries & outbox
        cfg.UseMessageRetry(r => r.Interval(5, TimeSpan.FromSeconds(2)));
        cfg.ConfigureEndpoints(ctx); // creates queues per consumer
    });
});

var app = builder.Build();

app.MapGet("/", () => "NotificationService up").WithTags("Health");

app.Run();
