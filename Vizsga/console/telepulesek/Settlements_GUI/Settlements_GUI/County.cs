using System;
using System.Collections.Generic;

namespace Settlements_GUI;

public partial class County
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Settlement> Settlements { get; set; } = new List<Settlement>();
}
