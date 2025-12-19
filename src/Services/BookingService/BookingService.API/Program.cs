
using BookingService.Infrastructure;
using BookingService.Application;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplicationService(builder.Configuration);


builder.Services.AddCarter();


var app = builder.Build();

app.MapCarter();

app.Run();
