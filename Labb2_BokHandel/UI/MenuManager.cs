using Labb2_BokHandel.Models;
using Labb2_BokHandel.Services;

namespace Labb2_BokHandel.UI;

public class MenuManager
{
    private readonly ButikService _butikService;
    private readonly BokService _bokService;

    public MenuManager(BokhandelContext context)
    {
        _butikService = new ButikService(context);
        _bokService = new BokService(context);
    }

    public void KörHuvudmeny()
    {
        while (true)
        {
            VisaHuvudmeny();
            var val = Console.ReadLine();

            switch (val)
            {
                case "1":
                    LagerhanteringMeny();
                    break;
                case "0":
                    Console.WriteLine("\n👋 Hej då!");
                    return;
                default:
                    Console.WriteLine("❌ Ogiltigt val!");
                    Pausa();
                    break;
            }
        }
    }

    private void VisaHuvudmeny()
    {
        Console.Clear();
        Console.WriteLine("╔════════════════════════════════════════╗");
        Console.WriteLine("║     BOKHANDEL - HUVUDMENY             ║");
        Console.WriteLine("╚════════════════════════════════════════╝");
        Console.WriteLine();
        Console.WriteLine("1. 📦 Lagerhantering");
        Console.WriteLine("0. 🚪 Avsluta");
        Console.WriteLine();
        Console.Write("Välj alternativ: ");
    }

    private void LagerhanteringMeny()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║        LAGERHANTERING                 ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("1. 👀 Visa lagersaldo för butik");
            Console.WriteLine("2. ➕ Lägg till bok i butik");
            Console.WriteLine("3. ➖ Ta bort bok från butik");
            Console.WriteLine("4. 📖 Visa sortiment");
            Console.WriteLine("0. ⬅️  Tillbaka");
            Console.WriteLine();
            Console.Write("Välj alternativ: ");

            var val = Console.ReadLine();

            switch (val)
            {
                case "1":
                    VisaLagersaldo();
                    break;
                case "2":
                    LäggTillBok();
                    break;
                case "3":
                    TaBortBok();
                    break;
                case "4":
                    _bokService.VisaSortiment();
                    Pausa();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("❌ Ogiltigt val!");
                    Pausa();
                    break;
            }
        }
    }

    private void VisaLagersaldo()
    {
        Console.Clear();
        Console.WriteLine("=== Välj butik ===\n");

        var butiker = _butikService.HämtaAllaButiker();
        foreach (var butik in butiker)
        {
            Console.WriteLine($"{butik.Id}. {butik.Butiksnamn} - {butik.Stad}");
        }

        Console.Write("\nAnge butik-ID: ");
        if (int.TryParse(Console.ReadLine(), out int butikId))
        {
            _butikService.VisaLagersaldo(butikId);
        }

        Pausa();
    }

    private void LäggTillBok()
    {
        Console.Clear();

        // Välj butik
        var butiker = _butikService.HämtaAllaButiker();
        Console.WriteLine("=== Välj butik ===\n");
        foreach (var butik in butiker)
        {
            Console.WriteLine($"{butik.Id}. {butik.Butiksnamn}");
        }
        Console.Write("\nAnge butik-ID: ");
        if (!int.TryParse(Console.ReadLine(), out int butikId))
        {
            Pausa();
            return;
        }

        // Visa böcker
        _bokService.VisaSortiment();

        // Välj bok
        Console.Write("\nAnge ISBN: ");
        var isbn = Console.ReadLine();

        if (string.IsNullOrEmpty(isbn))
        {
            Pausa();
            return;
        }

        // Antal
        Console.Write("Antal: ");
        if (!int.TryParse(Console.ReadLine(), out int antal))
        {
            Pausa();
            return;
        }

        _butikService.LäggTillBokIButik(butikId, isbn, antal);
        Pausa();
    }

    private void TaBortBok()
    {
        Console.Clear();

        // Välj butik
        var butiker = _butikService.HämtaAllaButiker();
        Console.WriteLine("=== Välj butik ===\n");
        foreach (var butik in butiker)
        {
            Console.WriteLine($"{butik.Id}. {butik.Butiksnamn}");
        }
        Console.Write("\nAnge butik-ID: ");
        if (!int.TryParse(Console.ReadLine(), out int butikId))
        {
            Pausa();
            return;
        }

        // Visa lagersaldo
        _butikService.VisaLagersaldo(butikId);

        // Välj bok
        Console.Write("\nAnge ISBN: ");
        var isbn = Console.ReadLine();

        if (string.IsNullOrEmpty(isbn))
        {
            Pausa();
            return;
        }

        // Antal
        Console.Write("Antal att ta bort: ");
        if (!int.TryParse(Console.ReadLine(), out int antal))
        {
            Pausa();
            return;
        }

        _butikService.TaBortBokFrånButik(butikId, isbn, antal);
        Pausa();
    }

    private void Pausa()
    {
        Console.WriteLine("\n⏸️  Tryck valfri tangent...");
        Console.ReadKey();
    }
}