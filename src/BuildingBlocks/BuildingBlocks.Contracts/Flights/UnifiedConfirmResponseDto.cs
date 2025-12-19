namespace BuildingBlocks.Contracts.Flights;

public sealed record UnifiedConfirmResponseDto(
    string Mode,                     // "Internal" | "Provider"
    string ProviderCode,
    string ConfirmationCode,
    DateTime ConfirmedAtUtc
);