
namespace BuildingBlocks.Contracts.Flights;

public sealed record UnifiedCancelResponseDto(
    string Mode,
    string ProviderCode,
    DateTime CancelledAtUtc,
     string? Message = null
);