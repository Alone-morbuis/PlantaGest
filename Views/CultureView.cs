using PlantaGest.Models;

namespace PlantaGest.Views;

public class CultureView
{
    public int AfficherMenu() =>
        ConsoleUi.Menu("Cultures",
        [
            "Ajouter une culture (semis)",
            "Lister les cultures",
            "Modifier une culture",
            "Supprimer une culture",
            "Rechercher par nom",
            "Lister les cultures d'une parcelle",
            "Date de récolte prévue d'une culture",
            "Cultures prêtes à récolter (7 jours)",
        ]);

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
            ConsoleUi.Info("Statut : 1. En cours   2. Récoltée   3. Abandonnée");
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
            ConsoleUi.Avertissement("Aucune culture enregistrée.");
            return;
        }

        ConsoleUi.TitreSection($"Liste des cultures ({cultures.Count})");

        var couleurs = new Dictionary<(int, int), ConsoleColor>();
        for (int i = 0; i < cultures.Count; i++)
            couleurs[(i, 6)] = cultures[i].Statut switch
            {
                StatutCulture.Recoltee => ConsoleUi.Primaire,
                StatutCulture.Abandonnee => ConsoleUi.Erreur,
                _ => ConsoleUi.Accent
            };

        ConsoleUi.Tableau(
            ["Id", "Parcelle", "Culture", "Surface (ha)", "Semis", "Récolte prévue", "Statut"],
            cultures.Select(c => new[]
            {
                c.Id.ToString(),
                c.ParcelleId.ToString(),
                c.Nom,
                c.SuperficieOccupeeHa.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture),
                ConsoleHelper.FormaterDate(c.DateSemis),
                ConsoleHelper.FormaterDate(c.DateRecoltePrevue()),
                LibelleStatut(c.Statut)
            }).ToList(),
            couleurs,
            droite: [true, true, false, true, false, false, false]);
    }

    public void AfficherDateRecolte(Culture culture)
    {
        Console.WriteLine();
        ConsoleUi.Info(
            $"Culture « {culture.Nom} » : semée le {ConsoleHelper.FormaterDate(culture.DateSemis)}, " +
            $"cycle de {culture.CycleJours} jours → récolte prévue le " +
            $"{ConsoleHelper.FormaterDate(culture.DateRecoltePrevue())}.");
    }

    public void AfficherPretes(List<Culture> cultures)
    {
        Console.WriteLine();
        if (cultures.Count == 0)
            ConsoleUi.Succes("Aucune culture à récolter dans les 7 prochains jours.");
        else
        {
            ConsoleUi.TitreSection("Prêtes à récolter (7 jours ou en retard)");
            AfficherListe(cultures);
        }
    }

    private static void AfficherParcellesDisponibles(List<Parcelle> parcelles)
    {
        if (parcelles.Count == 0)
        {
            ConsoleUi.Avertissement("Aucune parcelle enregistrée : ajoutez-en une dans le module Parcelles.");
            return;
        }

        ConsoleUi.TitreSection("Parcelles");
        ConsoleUi.Tableau(
            ["Id", "Nom", "Surface (ha)"],
            parcelles.Select(p => new[]
            {
                p.Id.ToString(),
                p.Nom,
                p.SuperficieHa.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
            }).ToList(),
            droite: [true, false, true]);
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