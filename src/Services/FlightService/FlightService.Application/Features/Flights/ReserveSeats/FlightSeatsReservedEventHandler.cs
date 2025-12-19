using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightService.Application.Features.Flights.ReserveSeats;

public class FlightSeatsReservedEventHandler : INotificationHandler<FlightSeatsReservedEvent>
{
    public Task Handle(FlightSeatsReservedEvent notification, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
