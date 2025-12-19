using BuildingBlocks.Contracts.Payments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Application.Interfaces.External.Flight;

public interface IFlightServiceClient
{
    Task<List<SearchFlightDto>> SearchFlightsAsync(string? origin, string? destination);
    Task<UnifiedReserveResultDto> ReserveAsync(
        UnifiedReserveRequestDto request,
        CancellationToken ct = default);
    Task<UnifiedConfirmResponseDto> ConfirmAsync(UnifiedConfirmRequestDto req, CancellationToken ct = default);
    Task<UnifiedCancelResponseDto> CancelAsync(UnifiedCancelRequestDto req, CancellationToken ct = default);
}
