using PlantaGest.Models;

namespace PlantaGest.Views;

public class RecolteView
{
    public int AfficherMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== RÉCOLTES ===");
        Console.WriteLine("1. Enregistrer une récolte");
        Console.WriteLine("2. Lister les récoltes");
        Console.WriteLine("3. Supprimer une récolte");
        Console.WriteLine("4. Rechercher par culture");
        Console.WriteLine("5. Rechercher par période");
        Console.WriteLine("0. Retour");
        return ConsoleHelper.LireChoix(5);
    }

    public Recolte SaisirRecolte(List<Culture> cultures)
    {
        AfficherCultures(cultures);
        return new Recolte
        {
            CultureId = ConsoleHelper.LireEntier("Id de la culture"),
            Date = ConsoleHelper.LireDate("Date de récolte (jj/mm/aaaa)", DateTime.Today),
            QuantiteKg = ConsoleHelper.LireDouble("Quantité récoltée (kg)")
        };
    }

    public int LireId() => ConsoleHelper.LireEntier("Id de la récolte");

    public int LireIdCulture() => ConsoleHelper.LireEntier("Id de la culture");

    /// <summary>Lit une période. La date de fin est incluse (jusqu'à la fin de la journée).</summary>
    public (DateTime Debut, DateTime Fin) LirePeriode()
    {
        DateTime debut = ConsoleHelper.LireDate("Date de début (jj/mm/aaaa)");
        DateTime fin = ConsoleHelper.LireDate("Date de fin (jj/mm/aaaa)");
        while (fin < debut)
        {
            ConsoleHelper.AfficherErreur("La date de fin doit être postérieure à la date de début.");
            fin = ConsoleHelper.LireDate("Date de fin (jj/mm/aaaa)");
        }
        return (debut.Date, fin.Date.AddDays(1).AddTicks(-1));
    }

    public bool ConfirmerSuppression(Recolte r) =>
        ConsoleHelper.Confirmer($"Supprimer la récolte n° {r.Id} ({r.QuantiteKg} kg) ?");

    public void AfficherListe(List<Recolte> recoltes)
    {
        Console.WriteLine();
        if (recoltes.Count == 0)
        {
            Console.WriteLine("Aucune récolte.");
            return;
        }

        Console.WriteLine($"{"Id",-5}{"Culture",-9}{"Date",-13}{"Quantité (kg)",-15}");
        Console.WriteLine(new string('-', 42));
        foreach (var r in recoltes)
            Console.WriteLine($"{r.Id,-5}{r.CultureId,-9}{ConsoleHelper.FormaterDate(r.Date),-13}{r.QuantiteKg,-15}");

        Console.WriteLine($"Total : {recoltes.Sum(r => r.QuantiteKg)} kg");
    }

    private static void AfficherCultures(List<Culture> cultures)
    {
        if (cultures.Count == 0)
        {
            Console.WriteLine("Aucune culture enregistrée : ajoutez-en une dans le module Cultures.");
            return;
        }

        Console.WriteLine("Cultures :");
        foreach (var c in cultures)
            Console.WriteLine($"  {c.Id} - {c.Nom} (semée le {ConsoleHelper.FormaterDate(c.DateSemis)})");
    }

    public void AfficherSucces(string message) => ConsoleHelper.AfficherSucces(message);
    public void AfficherErreur(string message) => ConsoleHelper.AfficherErreur(message);
    public void Pause() => ConsoleHelper.Pause();
}
