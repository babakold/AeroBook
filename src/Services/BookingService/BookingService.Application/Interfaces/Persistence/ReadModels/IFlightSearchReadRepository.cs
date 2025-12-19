namespace BookingService.Application.Interfaces.Persistence.ReadModels;

public interface IFlightSearchReadRepository
{
    Task<SearchFlightDto?> GetInternalAsync(string searchResultId, Guid flightId, CancellationToken ct = default);
    Task<SearchFlightDto?> GetProviderAsync(string searchResultId, string providerCode, string offerId, CancellationToken ct = default);
}
