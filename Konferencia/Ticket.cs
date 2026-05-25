using System;
using System.Collections.Generic;

namespace Konferencia;

public partial class Ticket
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public int? SessionId { get; set; }

    public virtual Session? Session { get; set; }
}
