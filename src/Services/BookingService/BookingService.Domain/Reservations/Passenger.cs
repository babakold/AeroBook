using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Domain.Reservations;

public sealed class Passenger
{
    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public DateTime BirthDate { get; private set; }
    public string Gender { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string Phone { get; private set; } = default!;

    private Passenger() { } // EF
    public Passenger(string first, string last, DateTime dob, string gender, string email, string phone)
    {
        FirstName = first; LastName = last; BirthDate = dob; Gender = gender; Email = email; Phone = phone;
    }
}