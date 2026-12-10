using PlantaGest.Models;

namespace PlantaGest.Views;

public class RendementView
{
    public int AfficherMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== RENDEMENT (kg/ha) ===");
        Console.WriteLine("1. Rendement d'une culture");
        Console.WriteLine("2. Rendement d'une parcelle");
        Console.WriteLine("3. Rendement moyen par type de culture");
        Console.WriteLine("4. Classement des cultures");
        Console.WriteLine("5. Classement des parcelles");
        Console.WriteLine("6. Rendement par année");
        Console.WriteLine("0. Retour");
        return ConsoleHelper.LireChoix(6);
    }

    public int LireIdCulture(List<Culture> cultures)
    {
        Console.WriteLine("Cultures :");
        foreach (var c in cultures)
            Console.WriteLine($"  {c.Id} - {c.Nom} (parcelle {c.ParcelleId}, {c.SuperficieOccupeeHa} ha)");
        return ConsoleHelper.LireEntier("Id de la culture");
    }

    public int LireIdParcelle(List<Parcelle> parcelles)
    {
        Console.WriteLine("Parcelles :");
        foreach (var p in parcelles)
            Console.WriteLine($"  {p.Id} - {p.Nom} ({p.SuperficieHa} ha)");
        return ConsoleHelper.LireEntier("Id de la parcelle");
    }

    public void AfficherRendements(string titre, List<Rendement> rendements)
    {
        Console.WriteLine();
        Console.WriteLine(titre);

        if (rendements.Count == 0)
        {
            Console.WriteLine("Aucune donnée à afficher.");
            return;
        }

        Console.WriteLine($"{"#",-4}{"Libellé",-22}{"Récolté (kg)",-15}{"Surface (ha)",-14}{"Rendement (kg/ha)",-18}");
        Console.WriteLine(new string('-', 73));
        for (int i = 0; i < rendements.Count; i++)
        {
            var r = rendements[i];
            Console.WriteLine($"{i + 1,-4}{r.Libelle,-22}{r.TotalRecolteKg,-15:F2}{r.SurfaceHa,-14:F2}{r.RendementKgHa,-18:F2}");
        }
    }

    public void AfficherErreur(string message) => ConsoleHelper.AfficherErreur(message);
    public void Pause() => ConsoleHelper.Pause();
}
