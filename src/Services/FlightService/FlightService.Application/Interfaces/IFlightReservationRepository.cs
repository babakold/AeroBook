using FlightService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightService.Application.Interfaces;

public interface IFlightReservationRepository
{
    Task<FlightReservation?> GetByIdAsync(Guid id, bool track = true, CancellationToken ct = default);
    Task<FlightReservation?> FindByFlightAndExternalAsync(Guid flightId, string externalBookingId, bool track = true, CancellationToken ct = default);
    Task AddAsync(FlightReservation reservation, CancellationToken ct = default);
}
