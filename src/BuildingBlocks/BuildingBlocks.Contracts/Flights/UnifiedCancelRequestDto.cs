namespace BuildingBlocks.Contracts.Flights;

public sealed record UnifiedCancelRequestDto(
    string ReservationReference,
    string? ProviderCode
);