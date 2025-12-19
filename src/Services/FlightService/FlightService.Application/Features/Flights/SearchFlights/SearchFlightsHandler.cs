using FlightService.Application.Interfaces.External;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightService.Application.Features.Flights.SearchFlights;

public class SearchFlightsHandler(IFlightRepository flightRepository, IEnumerable<IFlightProvider> providers) : IRequestHandler<SearchFlightsQuery, List<SearchFlightDto>>
{

    public async Task<List<SearchFlightDto>> Handle(SearchFlightsQuery request, CancellationToken cancellationToken)
    {

        // 1. pick enabled providers
        //var enabled = providers
        //   .Where(p => _options.EnabledProviders
        //      .Contains(p.ProviderCode, StringComparer.OrdinalIgnoreCase))
        //   .ToList();

        var enabled = providers.ToList();

        // 2. fire them in parallel
        var tasks = enabled
           .Select(p => p.SearchAsync(request))
           .ToList();

        await Task.WhenAll(tasks);

        // 3. flatten results
        var all = tasks
           .SelectMany(t => t.Result)
           .ToList();

        //return all;

        return await flightRepository.SearchAsync(request, cancellationToken);
    }
}
