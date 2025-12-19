using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightService.Infrastructure.External.FlightProviders;

public class FlightProviderResolver : IFlightProviderResolver
{
    private readonly IEnumerable<IFlightProvider> _providers;

    public FlightProviderResolver(IEnumerable<IFlightProvider> providers)
    {
        _providers = providers;
    }

    public IFlightProvider? Resolve(string providerCode)
    {
        return _providers.FirstOrDefault(p => p.ProviderCode == providerCode);
    }
}
