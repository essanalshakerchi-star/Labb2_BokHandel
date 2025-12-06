using Labb2_BokHandel.Models;
using Microsoft.EntityFrameworkCore;

namespace Labb2_BokHandel.Services;

public class ButikService
{
    private readonly BokhandelContext _context;

    public ButikService(BokhandelContext context)
    {
        _context = context;
    }

    public List<Butiker> HämtaAllaButiker()
    {
        return _context.Butikers
            .OrderBy(b => b.Butiksnamn)
            .ToList();
    }

    public void VisaLagersaldo(int butikId)
    {
        var butik = _context.Butikers
            .Include(b => b.LagerSaldos)
                .ThenInclude(ls => ls.IsbnNavigation)
            .FirstOrDefault(b => b.Id == butikId);

        if (butik == null)
        {
            Console.WriteLine("? Butiken hittades inte!");
            return;
        }

        Console.WriteLine($"\n=== Lagersaldo för {butik.Butiksnamn} ===\n");
        Console.WriteLine($"{"Bok",-40} {"Antal",-10}");
        Console.WriteLine(new string('-', 50));

        foreach (var saldo in butik.LagerSaldos.OrderBy(ls => ls.IsbnNavigation.Titel))
        {
            Console.WriteLine($"{saldo.IsbnNavigation.Titel,-40} {saldo.Antal,-10}");
        }

        Console.WriteLine($"\nTotalt antal böcker: {butik.LagerSaldos.Sum(ls => ls.Antal)}");
    }

    public bool LäggTillBokIButik(int butikId, string isbn, int antal)
    {
        try
        {
            var befintligtSaldo = _context.LagerSaldos
                .FirstOrDefault(ls => ls.ButikId == butikId && ls.Isbn == isbn);

            if (befintligtSaldo != null)
            {
                befintligtSaldo.Antal += antal;
            }
            else
            {
                var nyttSaldo = new LagerSaldo
                {
                    ButikId = butikId,
                    Isbn = isbn,
                    Antal = antal
                };
                _context.LagerSaldos.Add(nyttSaldo);
            }

            _context.SaveChanges();
            Console.WriteLine($"? Lade till {antal} böcker!");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"? Fel: {ex.Message}");
            return false;
        }
    }

    public bool TaBortBokFrånButik(int butikId, string isbn, int antal)
    {
        try
        {
            var saldo = _context.LagerSaldos
                .FirstOrDefault(ls => ls.ButikId == butikId && ls.Isbn == isbn);

            if (saldo == null)
            {
                Console.WriteLine("? Boken finns inte i denna butik!");
                return false;
            }

            if (saldo.Antal < antal)
            {
                Console.WriteLine($"? Det finns bara {saldo.Antal} st i lager!");
                return false;
            }

            saldo.Antal -= antal;

            if (saldo.Antal == 0)
            {
                _context.LagerSaldos.Remove(saldo);
            }

            _context.SaveChanges();
            Console.WriteLine($"? Tog bort {antal} böcker!");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"? Fel: {ex.Message}");
            return false;
        }
    }
}