using System;
using System.Collections.Generic;

namespace Settlements_GUI;

public partial class Settlement
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int CountyId { get; set; }

    public string? Region { get; set; }

    public int? Population { get; set; }

    public double? Areasize { get; set; }

    public virtual County County { get; set; } = null!;
}
