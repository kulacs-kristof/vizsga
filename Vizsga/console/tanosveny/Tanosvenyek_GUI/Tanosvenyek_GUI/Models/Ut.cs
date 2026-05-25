using System;
using System.Collections.Generic;

namespace Tanosvenyek_GUI.Models;

public partial class Ut
{
    public int Azon { get; set; }

    public string Nev { get; set; } = null!;

    public decimal Hossz { get; set; }

    public int Allomas { get; set; }

    public decimal Ido { get; set; }

    public bool Vezetes { get; set; }
    public string vezetes_szoveg { get { return Vezetes ? "igen" : "nem"; } }

    public int Telepulesid { get; set; }

    public virtual Telepule Telepules { get; set; } = null!;
}
