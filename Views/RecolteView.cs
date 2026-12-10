using PlantaGest.Models;

namespace PlantaGest.Views;

public class RecolteView
{
    public int AfficherMenu() =>
        ConsoleUi.Menu("Récoltes",
        [
            "Enregistrer une récolte",
            "Lister les récoltes",
            "Supprimer une récolte",
            "Rechercher par culture",
            "Rechercher par période",
        ]);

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
            ConsoleUi.Avertissement("Aucune récolte enregistrée.");
            return;
        }

        ConsoleUi.TitreSection($"Liste des récoltes ({recoltes.Count})");

        var couleurs = new Dictionary<(int, int), ConsoleColor>();
        for (int i = 0; i < recoltes.Count; i++)
            couleurs[(i, 3)] = ConsoleUi.Primaire;

        ConsoleUi.Tableau(
            ["Id", "Culture", "Date", "Quantité (kg)"],
            recoltes.Select(r => new[]
            {
                r.Id.ToString(),
                r.CultureId.ToString(),
                ConsoleHelper.FormaterDate(r.Date),
                r.QuantiteKg.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
            }).ToList(),
            couleurs,
            droite: [true, true, false, true]);

        Console.ForegroundColor = ConsoleUi.Accent;
        Console.WriteLine($"  Total : {recoltes.Sum(r => r.QuantiteKg):0.##} kg");
        Console.ResetColor();
    }

    private static void AfficherCultures(List<Culture> cultures)
    {
        if (cultures.Count == 0)
        {
            ConsoleUi.Avertissement("Aucune culture enregistrée : ajoutez-en une dans le module Cultures.");
            return;
        }

        ConsoleUi.TitreSection("Cultures");
        ConsoleUi.Tableau(
            ["Id", "Culture", "Semis"],
            cultures.Select(c => new[]
            {
                c.Id.ToString(),
                c.Nom,
                ConsoleHelper.FormaterDate(c.DateSemis)
            }).ToList(),
            droite: [true, false, false]);
    }

    public void AfficherSucces(string message) => ConsoleHelper.AfficherSucces(message);
    public void AfficherErreur(string message) => ConsoleHelper.AfficherErreur(message);
    public void Pause() => ConsoleHelper.Pause();
}
