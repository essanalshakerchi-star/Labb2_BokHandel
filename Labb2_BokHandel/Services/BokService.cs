using Labb2_BokHandel.Models;
using Microsoft.EntityFrameworkCore;

namespace Labb2_BokHandel.Services;

public class BokService
{
    private readonly BokhandelContext _context;

    public BokService(BokhandelContext context)
    {
        _context = context;
    }

    public List<Böcker> HämtaAllaBöcker()
    {
        return _context.Böckers
            .Include(b => b.Författare)
            .Include(b => b.Förlag)
            .OrderBy(b => b.Titel)
            .ToList();
    }

    public void VisaSortiment()
    {
        var böcker = HämtaAllaBöcker();

        Console.WriteLine("\n=== Alla böcker i sortimentet ===\n");
        Console.WriteLine($"{"ISBN",-15} {"Titel",-40} {"Författare",-30} {"Pris",-10}");
        Console.WriteLine(new string('-', 95));

        foreach (var bok in böcker)
        {
            var författare = $"{bok.Författare?.Förnamn} {bok.Författare?.Efternamn}";
            Console.WriteLine($"{bok.Isbn13,-15} {bok.Titel,-40} {författare,-30} {bok.Pris,-10:C}");
        }
    }
}