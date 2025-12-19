using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Domain.Reservations;

public enum FlightHoldStatus
{
    Held,
    Confirmed,
    Cancelled,
    Expired,
    Failed
}