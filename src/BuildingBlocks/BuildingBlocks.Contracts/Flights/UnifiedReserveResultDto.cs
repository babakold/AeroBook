
namespace BuildingBlocks.Contracts.Flights;

public sealed record UnifiedReserveResultDto(
     string Mode,                    // "Internal" or "Provider"
    string ProviderCode,            // "FlightService" or external provider code
    string ReservationId,
    string ProviderReservationRef,
    string ConfirmationCode,
    DateTime CreatedAtUtc,
    DateTime ExpiresAtUtc,
    int? RemainingSeats = null,
    IDictionary<string, string>? Metadata = null);
