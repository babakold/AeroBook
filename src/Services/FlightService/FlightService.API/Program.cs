using BuildingBlocks.Contracts.Flights;
using Carter;
using FlightService.Application;
using FlightService.Application.Features.Flights.SearchFlights;
using FlightService.Infrastructure;
using Mapster;

var builder = WebApplication.CreateBuilder(args);

TypeAdapterConfig.GlobalSettings.Scan(typeof(SearchFlightDtoMapping).Assembly);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplicationService(builder.Configuration);

builder.Services.AddCarter();


var app = builder.Build();

app.MapCarter();

app.Run();
