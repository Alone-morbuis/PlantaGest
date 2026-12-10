using PlantaGest.Models;

namespace PlantaGest.Views;

public class ParcelleView
{
    public int AfficherMenu() =>
        ConsoleUi.Menu("Parcelles",
        [
            "Ajouter une parcelle",
            "Lister les parcelles",
            "Modifier une parcelle",
            "Supprimer une parcelle",
            "Rechercher par nom ou localisation",
            "Filtrer par statut (propre / louée)",
            "Surface disponible d'une parcelle",
        ]);

    /// <summary>Saisie d'une parcelle. Si <paramref name="existant"/> est fourni, Entrée garde la valeur actuelle.</summary>
    public Parcelle SaisirParcelle(List<Bailleur> bailleurs, Parcelle? existant = null)
    {
        var parcelle = new Parcelle
        {
            Nom = ConsoleHelper.LireTexte("Nom de la parcelle", existant?.Nom),
            SuperficieHa = ConsoleHelper.LireDouble("Superficie (ha)", existant?.SuperficieHa),
            Localisation = ConsoleHelper.LireTexte("Localisation", existant?.Localisation, obligatoire: false)
        };

        ConsoleUi.Info("Statut : 1. Propre   2. Louée");
        int? statutActuel = existant is null ? null : (existant.EstLouee() ? 2 : 1);
        int choix = ConsoleHelper.LireEntierDans("Statut", 1, 2, statutActuel);
        parcelle.Statut = choix == 2 ? StatutParcelle.Louee : StatutParcelle.Propre;

        if (parcelle.Statut == StatutParcelle.Louee)
        {
            AfficherBailleurs(bailleurs);
            parcelle.BailleurId = ConsoleHelper.LireEntier("Id du bailleur", existant?.BailleurId);
            decimal? loyerActuel = existant is { CoutLocation: > 0 } ? existant.CoutLocation : null;
            parcelle.CoutLocation = ConsoleHelper.LireDecimal("Coût de location (FCFA)", loyerActuel);
        }

        return parcelle;
    }

    public int LireId() => ConsoleHelper.LireEntier("Id de la parcelle");

    public string LireMot() => ConsoleHelper.LireTexte("Mot à rechercher (nom ou localisation)");

    public StatutParcelle LireStatutFiltre()
    {
        ConsoleUi.Info("Statut : 1. Propre   2. Louée");
        return ConsoleHelper.LireEntierDans("Statut", 1, 2) == 2 ? StatutParcelle.Louee : StatutParcelle.Propre;
    }

    public bool ConfirmerSuppression(Parcelle p) =>
        ConsoleHelper.Confirmer($"Supprimer la parcelle « {p.Nom} » ?");

    public void AfficherListe(List<Parcelle> parcelles)
    {
        Console.WriteLine();
        if (parcelles.Count == 0)
        {
            ConsoleUi.Avertissement("Aucune parcelle enregistrée.");
            return;
        }

        ConsoleUi.TitreSection($"Liste des parcelles ({parcelles.Count})");

        var couleurs = new Dictionary<(int, int), ConsoleColor>();
        for (int i = 0; i < parcelles.Count; i++)
            couleurs[(i, 4)] = parcelles[i].EstLouee() ? ConsoleUi.Accent : ConsoleUi.Primaire;

        ConsoleUi.Tableau(
            ["Id", "Nom", "Surface (ha)", "Localisation", "Statut", "Loyer (FCFA)"],
            parcelles.Select(p => new[]
            {
                p.Id.ToString(),
                p.Nom,
                p.SuperficieHa.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture),
                string.IsNullOrEmpty(p.Localisation) ? "—" : p.Localisation,
                p.EstLouee() ? "Louée" : "Propre",
                p.CoutLocation > 0 ? p.CoutLocation.ToString("N0", System.Globalization.CultureInfo.InvariantCulture) : "—"
            }).ToList(),
            couleurs,
            droite: [true, false, true, false, false, true]);
    }

    public void AfficherSurfaceDisponible(Parcelle parcelle, double disponible)
    {
        Console.WriteLine();
        ConsoleUi.Panneau($"Surface — {parcelle.Nom}",
            ("Superficie totale", $"{parcelle.SuperficieHa:0.##} ha"),
            ("Surface occupée", $"{parcelle.SuperficieHa - disponible:0.##} ha"),
            ("Surface disponible", $"{disponible:0.##} ha"));
    }

    private static void AfficherBailleurs(List<Bailleur> bailleurs)
    {
        if (bailleurs.Count == 0)
        {
            ConsoleUi.Avertissement("Aucun bailleur enregistré : ajoutez-en un dans le module Bailleurs.");
            return;
        }

        ConsoleUi.TitreSection("Bailleurs disponibles");
        ConsoleUi.Tableau(
            ["Id", "Nom", "Téléphone"],
            bailleurs.Select(b => new[]
            {
                b.Id.ToString(),
                b.Nom,
                string.IsNullOrEmpty(b.Telephone) ? "—" : b.Telephone
            }).ToList(),
            droite: [true, false, false]);
    }

    public void AfficherSucces(string message) => ConsoleHelper.AfficherSucces(message);
    public void AfficherErreur(string message) => ConsoleHelper.AfficherErreur(message);
    public void Pause() => ConsoleHelper.Pause();
}