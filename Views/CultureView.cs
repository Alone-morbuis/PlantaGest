using PlantaGest.Models;

namespace PlantaGest.Views;

public class CultureView
{
    public int AfficherMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== CULTURES ===");
        Console.WriteLine("1. Ajouter une culture (semis)");
        Console.WriteLine("2. Lister les cultures");
        Console.WriteLine("3. Modifier une culture");
        Console.WriteLine("4. Supprimer une culture");
        Console.WriteLine("5. Rechercher par nom");
        Console.WriteLine("6. Lister les cultures d'une parcelle");
        Console.WriteLine("7. Date de récolte prévue d'une culture");
        Console.WriteLine("8. Cultures prêtes à récolter (7 jours)");
        Console.WriteLine("0. Retour");
        return ConsoleHelper.LireChoix(8);
    }

    /// <summary>
    /// Saisie d'une culture. À la modification (<paramref name="existant"/> fourni),
    /// Entrée garde la valeur actuelle et le statut peut être changé.
    /// </summary>
    public Culture SaisirCulture(List<Parcelle> parcelles, Culture? existant = null)
    {
        AfficherParcellesDisponibles(parcelles);

        var culture = new Culture
        {
            ParcelleId = ConsoleHelper.LireEntier("Id de la parcelle", existant?.ParcelleId),
            Nom = ConsoleHelper.LireTexte("Nom de la culture (maïs, manioc...)", existant?.Nom),
            SuperficieOccupeeHa = ConsoleHelper.LireDouble("Surface occupée (ha)", existant?.SuperficieOccupeeHa),
            DateSemis = ConsoleHelper.LireDate("Date de semis (jj/mm/aaaa)", existant?.DateSemis),
            CycleJours = ConsoleHelper.LireEntier("Durée du cycle (jours)", existant?.CycleJours)
        };

        if (existant is not null)
        {
            Console.WriteLine("Statut : 1. En cours   2. Récoltée   3. Abandonnée");
            int actuel = existant.Statut switch
            {
                StatutCulture.EnCours => 1,
                StatutCulture.Recoltee => 2,
                _ => 3
            };
            int choix = ConsoleHelper.LireEntierDans("Statut", 1, 3, actuel);
            culture.Statut = choix switch
            {
                1 => StatutCulture.EnCours,
                2 => StatutCulture.Recoltee,
                _ => StatutCulture.Abandonnee
            };
        }

        return culture;
    }

    public int LireId() => ConsoleHelper.LireEntier("Id de la culture");

    public int LireIdParcelle() => ConsoleHelper.LireEntier("Id de la parcelle");

    public string LireMot() => ConsoleHelper.LireTexte("Nom à rechercher");

    public bool ConfirmerSuppression(Culture c) =>
        ConsoleHelper.Confirmer($"Supprimer la culture « {c.Nom} » ?");

    public void AfficherListe(List<Culture> cultures)
    {
        Console.WriteLine();
        if (cultures.Count == 0)
        {
            Console.WriteLine("Aucune culture.");
            return;
        }

        Console.WriteLine($"{"Id",-5}{"Parcelle",-10}{"Culture",-16}{"Surface",-10}{"Semis",-13}{"Récolte",-13}{"Statut",-12}");
        Console.WriteLine(new string('-', 79));
        foreach (var c in cultures)
        {
            Console.WriteLine(
                $"{c.Id,-5}{c.ParcelleId,-10}{c.Nom,-16}{c.SuperficieOccupeeHa,-10}" +
                $"{ConsoleHelper.FormaterDate(c.DateSemis),-13}{ConsoleHelper.FormaterDate(c.DateRecoltePrevue()),-13}{LibelleStatut(c.Statut),-12}");
        }
    }

    public void AfficherDateRecolte(Culture culture)
    {
        Console.WriteLine();
        Console.WriteLine(
            $"Culture « {culture.Nom} » : semée le {ConsoleHelper.FormaterDate(culture.DateSemis)}, " +
            $"cycle de {culture.CycleJours} jours, récolte prévue le {ConsoleHelper.FormaterDate(culture.DateRecoltePrevue())}.");
    }

    public void AfficherPretes(List<Culture> cultures)
    {
        Console.WriteLine();
        Console.WriteLine(cultures.Count == 0
            ? "Aucune culture à récolter dans les 7 prochains jours."
            : "Cultures prêtes à récolter dans les 7 prochains jours (ou en retard) :");
        if (cultures.Count > 0) AfficherListe(cultures);
    }

    private static void AfficherParcellesDisponibles(List<Parcelle> parcelles)
    {
        if (parcelles.Count == 0)
        {
            Console.WriteLine("Aucune parcelle enregistrée : ajoutez-en une dans le module Parcelles.");
            return;
        }

        Console.WriteLine("Parcelles :");
        foreach (var p in parcelles)
            Console.WriteLine($"  {p.Id} - {p.Nom} ({p.SuperficieHa} ha)");
    }

    private static string LibelleStatut(StatutCulture s) => s switch
    {
        StatutCulture.EnCours => "En cours",
        StatutCulture.Recoltee => "Récoltée",
        _ => "Abandonnée"
    };

    public void AfficherSucces(string message) => ConsoleHelper.AfficherSucces(message);
    public void AfficherErreur(string message) => ConsoleHelper.AfficherErreur(message);
    public void Pause() => ConsoleHelper.Pause();
}
