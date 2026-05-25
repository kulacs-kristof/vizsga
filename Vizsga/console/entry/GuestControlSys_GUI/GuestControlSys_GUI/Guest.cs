using System;
using System.Collections.Generic;

namespace GuestControlSys_GUI;

public partial class Guest
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string CardNum { get; set; } = null!;

    public DateTime EnterDate { get; set; }
}
