using System;
using System.Collections.Generic;

namespace Pilots_GUI;

public partial class Pilot
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Gender { get; set; }

    public DateTime? Birthdate { get; set; }

    public string? Nation { get; set; }
}
