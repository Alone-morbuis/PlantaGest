using PlantaGest.Models;

namespace PlantaGest.Views;

public class ParcelleView
{
    public int AfficherMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== PARCELLES ===");
        Console.WriteLine("1. Ajouter une parcelle");
        Console.WriteLine("2. Lister les parcelles");
        Console.WriteLine("3. Modifier une parcelle");
        Console.WriteLine("4. Supprimer une parcelle");
        Console.WriteLine("5. Rechercher par nom ou localisation");
        Console.WriteLine("6. Filtrer par statut (propre / louée)");
        Console.WriteLine("7. Surface disponible d'une parcelle");
        Console.WriteLine("0. Retour");
        return ConsoleHelper.LireChoix(7);
    }

    /// <summary>Saisie d'une parcelle. Si <paramref name="existant"/> est fourni, Entrée garde la valeur actuelle.</summary>
    public Parcelle SaisirParcelle(List<Bailleur> bailleurs, Parcelle? existant = null)
    {
        var parcelle = new Parcelle
        {
            Nom = ConsoleHelper.LireTexte("Nom de la parcelle", existant?.Nom),
            SuperficieHa = ConsoleHelper.LireDouble("Superficie (ha)", existant?.SuperficieHa),
            Localisation = ConsoleHelper.LireTexte("Localisation", existant?.Localisation, obligatoire: false)
        };

        Console.WriteLine("Statut : 1. Propre   2. Louée");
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
        Console.WriteLine("Statut : 1. Propre   2. Louée");
        return ConsoleHelper.LireEntierDans("Statut", 1, 2) == 2 ? StatutParcelle.Louee : StatutParcelle.Propre;
    }

    public bool ConfirmerSuppression(Parcelle p) =>
        ConsoleHelper.Confirmer($"Supprimer la parcelle « {p.Nom} » ?");

    public void AfficherListe(List<Parcelle> parcelles)
    {
        Console.WriteLine();
        if (parcelles.Count == 0)
        {
            Console.WriteLine("Aucune parcelle.");
            return;
        }

        Console.WriteLine($"{"Id",-5}{"Nom",-20}{"Surface (ha)",-14}{"Localisation",-20}{"Statut",-8}{"Loyer",-10}");
        Console.WriteLine(new string('-', 77));
        foreach (var p in parcelles)
        {
            string statut = p.EstLouee() ? "Louée" : "Propre";
            Console.WriteLine($"{p.Id,-5}{p.Nom,-20}{p.SuperficieHa,-14}{p.Localisation,-20}{statut,-8}{p.CoutLocation,-10}");
        }
    }

    public void AfficherSurfaceDisponible(Parcelle parcelle, double disponible)
    {
        Console.WriteLine();
        Console.WriteLine($"Parcelle « {parcelle.Nom} » : {disponible} ha disponibles sur {parcelle.SuperficieHa} ha.");
    }

    private static void AfficherBailleurs(List<Bailleur> bailleurs)
    {
        if (bailleurs.Count == 0)
        {
            Console.WriteLine("Aucun bailleur enregistré : ajoutez-en un dans le module Bailleurs.");
            return;
        }

        Console.WriteLine("Bailleurs disponibles :");
        foreach (var b in bailleurs)
            Console.WriteLine($"  {b.Id} - {b.Nom}");
    }

    public void AfficherSucces(string message) => ConsoleHelper.AfficherSucces(message);
    public void AfficherErreur(string message) => ConsoleHelper.AfficherErreur(message);
    public void Pause() => ConsoleHelper.Pause();
}
