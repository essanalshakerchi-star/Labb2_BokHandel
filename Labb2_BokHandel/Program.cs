using Labb2_BokHandel.Models;
using Labb2_BokHandel.UI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Labb2_BokHandel;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("🚀 Startar Bokhandel-appen...\n");

        try
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
            {
                Console.WriteLine("❌ Connection string saknas!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("✅ Connection string laddad");

            var optionsBuilder = new DbContextOptionsBuilder<BokhandelContext>();
            optionsBuilder.UseSqlServer(connectionString);

            using var context = new BokhandelContext(optionsBuilder.Options);

            if (context.Database.CanConnect())
            {
                Console.WriteLine("✅ Ansluten till databasen!");
                Console.WriteLine($"📊 Databas: {context.Database.GetDbConnection().Database}");

                Console.WriteLine("\nTryck valfri tangent för att starta...");
                Console.ReadKey();

                // Starta menyn
                var menuManager = new MenuManager(context);
                menuManager.KörHuvudmeny();
            }
            else
            {
                Console.WriteLine("❌ Kan inte ansluta!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ FEL: {ex.Message}");
        }

        Console.WriteLine("\n👋 Programmet avslutas...");
        Console.ReadKey();
    }
}