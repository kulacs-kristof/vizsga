using System;
using System.Collections.Generic;

namespace Fligzhts_GDFsgfds;

public partial class Airline
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Flight> Flights { get; set; } = new List<Flight>();
}
