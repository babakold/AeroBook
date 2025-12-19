
namespace BuildingBlocks.Contracts.Flights;

public sealed record UnifiedReserveRequestDto(
    Guid? FlightId,                 // internal path
    int? Seats,
    string? ProviderCode,           // provider path
    string? RowVersion,
    string? OfferId,
    IReadOnlyList<PassengerDto>? Passengers,
    ContactInfoDto? Contact,
    string? PaymentToken,
    string? IdempotencyKey,        // for provider idempotency
    string? ExternalBookingId
    );
