using System;
using System.Collections.Generic;

namespace Labb2_BokHandel.Models;

public partial class Förlag
{
    public int Id { get; set; }

    public string Förlagsnamn { get; set; } = null!;

    public string Land { get; set; } = null!;

    public string? Kontaktperson { get; set; }

    public string? Email { get; set; }

    public string? Telefon { get; set; }

    public virtual ICollection<Böcker> Böckers { get; set; } = new List<Böcker>();
}
