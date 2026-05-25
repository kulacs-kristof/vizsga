using System;
using System.Collections.Generic;

namespace Fligzhts_GDFsgfds;

public partial class Flight
{
    public int Id { get; set; }

    public string Destination { get; set; } = null!;

    public string Gate { get; set; } = null!;

    public DateTime Date { get; set; }

    public int? AirlineId { get; set; }

    public decimal? FlightDuration { get; set; }

    public int Price { get; set; }

    public virtual Airline? Airline { get; set; }
}
