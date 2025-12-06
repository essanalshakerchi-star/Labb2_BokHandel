using System;
using System.Collections.Generic;

namespace Labb2_BokHandel.Models;

public partial class VwKundorderhistorik
{
    public string Kund { get; set; } = null!;

    public DateTime Orderdatum { get; set; }

    public string Butiksnamn { get; set; } = null!;

    public decimal Totalpris { get; set; }

    public string Status { get; set; } = null!;

    public int? AntalBöcker { get; set; }
}
