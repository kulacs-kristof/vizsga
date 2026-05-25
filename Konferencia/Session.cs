using System;
using System.Collections.Generic;

namespace Konferencia;

public partial class Session
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public DateTime StartTime { get; set; }

    public string Performer { get; set; } = null!;

    public int Lenght { get; set; }

    public int Price { get; set; }

    public int RoomId { get; set; }

    public virtual Room Room { get; set; } = null!;

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
