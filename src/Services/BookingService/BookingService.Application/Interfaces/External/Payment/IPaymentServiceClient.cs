using BuildingBlocks.Contracts.Payments;

namespace BookingService.Application.Interfaces.External.Payment;

public interface IPaymentServiceClient
{
    Task<CreatePaymentResponseDto> CreatePaymentAsync(CreatePaymentRequestDto request, CancellationToken ct = default);
}