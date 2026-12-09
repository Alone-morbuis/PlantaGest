using PlantaGest.Models;

namespace PlantaGest.Views;

public class BailleurView
{
    public int AfficherMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== BAILLEURS ===");
        Console.WriteLine("1. Ajouter un bailleur");
        Console.WriteLine("2. Lister les bailleurs");
        Console.WriteLine("3. Modifier un bailleur");
        Console.WriteLine("4. Supprimer un bailleur");
        Console.WriteLine("5. Rechercher par nom");
        Console.WriteLine("6. Parcelles d'un bailleur et total des loyers");
        Console.WriteLine("0. Retour");
        return ConsoleHelper.LireChoix(6);
    }

    public Bailleur SaisirBailleur(Bailleur? existant = null) => new()
    {
        Nom = ConsoleHelper.LireTexte("Nom du bailleur", existant?.Nom),
        Telephone = ConsoleHelper.LireTexte("Téléphone", existant?.Telephone, obligatoire: false)
    };

    public int LireId() => ConsoleHelper.LireEntier("Id du bailleur");

    public string LireMot() => ConsoleHelper.LireTexte("Nom à rechercher");

    public bool ConfirmerSuppression(Bailleur b) =>
        ConsoleHelper.Confirmer($"Supprimer le bailleur « {b.Nom} » ?");

    public void AfficherListe(List<Bailleur> bailleurs)
    {
        Console.WriteLine();
        if (bailleurs.Count == 0)
        {
            Console.WriteLine("Aucun bailleur.");
            return;
        }

        Console.WriteLine($"{"Id",-5}{"Nom",-28}{"Téléphone",-16}");
        Console.WriteLine(new string('-', 49));
        foreach (var b in bailleurs)
            Console.WriteLine($"{b.Id,-5}{b.Nom,-28}{b.Telephone,-16}");
    }

    public void AfficherParcellesEtLoyers(Bailleur bailleur, List<Parcelle> parcelles, decimal totalLoyers)
    {
        Console.WriteLine();
        Console.WriteLine($"Bailleur : {bailleur.Nom} (Id {bailleur.Id})");

        if (parcelles.Count == 0)
        {
            Console.WriteLine("Aucune parcelle louée à ce bailleur.");
            return;
        }

        Console.WriteLine($"{"Id",-5}{"Parcelle",-24}{"Superficie (ha)",-17}{"Loyer",-12}");
        Console.WriteLine(new string('-', 58));
        foreach (var p in parcelles)
            Console.WriteLine($"{p.Id,-5}{p.Nom,-24}{p.SuperficieHa,-17}{p.CoutLocation,-12}");

        Console.WriteLine($"Total des loyers : {totalLoyers}");
    }

    public void AfficherSucces(string message) => ConsoleHelper.AfficherSucces(message);
    public void AfficherErreur(string message) => ConsoleHelper.AfficherErreur(message);
    public void Pause() => ConsoleHelper.Pause();
}
