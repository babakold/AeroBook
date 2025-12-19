using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.Contracts.Events.Payments;

public sealed record PaymentSucceededEvent(
    Guid PaymentId,
    Guid ReservationId,
    decimal Amount,
    string Currency,
    string ProviderPaymentId,
    string CustomerEmail,              
    DateTime OccurredAtUtc);