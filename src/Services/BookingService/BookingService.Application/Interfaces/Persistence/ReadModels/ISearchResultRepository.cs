using BookingService.Domain.Search;

namespace BookingService.Application.Interfaces.Persistence.ReadModels;

public interface ISearchResultRepository
{
    Task<string> SaveAsync(FlightSearchResult result, CancellationToken cancellationToken = default);
}
