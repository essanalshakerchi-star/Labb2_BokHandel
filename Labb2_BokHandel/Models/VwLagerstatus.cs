using System;
using System.Collections.Generic;

namespace Labb2_BokHandel.Models;

public partial class VwLagerstatus
{
    public string Butiksnamn { get; set; } = null!;

    public string Stad { get; set; } = null!;

    public string Titel { get; set; } = null!;

    public int Antal { get; set; }

    public decimal Pris { get; set; }

    public decimal? Lagervärde { get; set; }
}
