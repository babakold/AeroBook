namespace FlightService.Application.Interfaces.External;

public interface IFlightProviderResolver
{
    IFlightProvider? Resolve(string providerCode);
}
