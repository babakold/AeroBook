using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightService.Application.Interfaces.External.Providers.Contracts;

public sealed record ProviderCancelResult(
    string ProviderCode,
    string ReservationReference,
    DateTime CancelledAtUtc,
    string? ProviderMessage = null);