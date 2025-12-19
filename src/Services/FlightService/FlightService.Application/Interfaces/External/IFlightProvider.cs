using FlightService.Application.Features.Flights.SearchFlights;
using FlightService.Application.Interfaces.External.Providers.Contracts;

namespace FlightService.Application.Interfaces.External;

public interface IFlightProvider
{
    string ProviderCode { get; }
    Task<IEnumerable<SearchFlightDto>> SearchAsync(SearchFlightsQuery query);
    Task<ProviderReserveResponse> ReserveAsync(ProviderReserveRequest request, CancellationToken ct = default);
    Task<ProviderConfirmResult> ConfirmReservationAsync(
       string reservationReference,
       CancellationToken ct = default);

    Task<ProviderCancelResult> CancelReservationAsync(
        string reservationReference,
        CancellationToken ct = default);
}
