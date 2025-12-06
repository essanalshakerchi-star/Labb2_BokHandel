using System;
using System.Collections.Generic;

namespace Labb2_BokHandel.Models;

public partial class Butiker
{
    public int Id { get; set; }

    public string Butiksnamn { get; set; } = null!;

    public string Gatuadress { get; set; } = null!;

    public string Postnummer { get; set; } = null!;

    public string Stad { get; set; } = null!;

    public string? Telefon { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<LagerSaldo> LagerSaldos { get; set; } = new List<LagerSaldo>();

    public virtual ICollection<Ordrar> Ordrars { get; set; } = new List<Ordrar>();
}
