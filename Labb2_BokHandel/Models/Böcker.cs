using System;
using System.Collections.Generic;

namespace Labb2_BokHandel.Models;

public partial class Böcker
{
    public string Isbn13 { get; set; } = null!;

    public string Titel { get; set; } = null!;

    public string Språk { get; set; } = null!;

    public decimal Pris { get; set; }

    public DateOnly Utgivningsdatum { get; set; }

    public int FörfattareId { get; set; }

    public int FörlagId { get; set; }

    public int? AntalSidor { get; set; }

    public string? Genre { get; set; }

    public string? Beskrivning { get; set; }

    public virtual Författare Författare { get; set; } = null!;

    public virtual Förlag Förlag { get; set; } = null!;

    public virtual ICollection<LagerSaldo> LagerSaldos { get; set; } = new List<LagerSaldo>();

    public virtual ICollection<OrderRader> OrderRaders { get; set; } = new List<OrderRader>();
}
