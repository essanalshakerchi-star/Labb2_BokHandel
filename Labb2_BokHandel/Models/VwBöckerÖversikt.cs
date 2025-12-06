using System;
using System.Collections.Generic;

namespace Labb2_BokHandel.Models;

public partial class VwBöckerÖversikt
{
    public string Isbn13 { get; set; } = null!;

    public string Titel { get; set; } = null!;

    public string Författare { get; set; } = null!;

    public string Förlag { get; set; } = null!;

    public string? Genre { get; set; }

    public string Språk { get; set; } = null!;

    public decimal Pris { get; set; }

    public DateOnly Utgivningsdatum { get; set; }

    public int? AntalSidor { get; set; }
}
