using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Domain.Reservations;

public enum ReservationStatus
{
    Draft,     // just created, no holds yet
    Held,      // at least one flight held
    Confirmed, // all items confirmed (after payment)
    Cancelled,
    Failed,
    PaymentFailed
}