
using System.Globalization;
using PlantaGest.Models;

namespace PlantaGest.Views;

public class BailleurView
{
    public int AfficherMenu() =>
        ConsoleUi.Menu("Bailleurs",
        [
            "Ajouter un bailleur",
            "Lister les bailleurs",
            "Modifier un bailleur",
            "Supprimer un bailleur",
            "Rechercher par nom",
            "Parcelles d'un bailleur et total des loyers"
        ]);

    public Bailleur SaisirBailleur(Bailleur? existant = null) => new()
    {
        Nom = ConsoleHelper.LireTexte(
            "Nom du bailleur",
            existant?.Nom),

        Telephone = ConsoleHelper.LireTexte(
            "Téléphone",
            existant?.Telephone,
            obligatoire: false)
    };

    public int LireId() =>
        ConsoleHelper.LireEntier("Id du bailleur");

    public string LireMot() =>
        ConsoleHelper.LireTexte("Nom à rechercher");

    public bool ConfirmerSuppression(Bailleur b) =>
        ConsoleHelper.Confirmer(
            $"Supprimer le bailleur « {b.Nom} » ?");

    public void AfficherListe(List<Bailleur> bailleurs)
    {
        Console.WriteLine();

        if (bailleurs.Count == 0)
        {
            ConsoleUi.Avertissement("Aucun bailleur enregistré.");
            return;
        }

        ConsoleUi.TitreSection(
            $"Liste des bailleurs ({bailleurs.Count})");

        ConsoleUi.Tableau(
            ["Id", "Nom", "Téléphone"],
            bailleurs.Select(b => new[]
            {
                b.Id.ToString(),
                b.Nom,
                string.IsNullOrWhiteSpace(b.Telephone)
                    ? "—" : b.Telephone
            }).ToList(),
            droite: [true, false, false]);
    }

    public void AfficherParcellesEtLoyers(
        Bailleur bailleur,
        List<Parcelle> parcelles,
        decimal totalLoyers)
    {
        Console.WriteLine();

        ConsoleUi.Panneau(
            "Situation du bailleur",
            ("Bailleur", bailleur.Nom),
            ("Identifiant", bailleur.Id.ToString()),
            ("Téléphone",
                string.IsNullOrWhiteSpace(bailleur.Telephone)
                    ? "—" : bailleur.Telephone));

        if (parcelles.Count == 0)
        {
            ConsoleUi.Info(
                "Aucune parcelle louée à ce bailleur.");

            return;
        }

        ConsoleUi.TitreSection(
            $"Parcelles louées ({parcelles.Count})");

        var couleurs = new Dictionary<(int, int), ConsoleColor>();

        for (int i = 0; i < parcelles.Count; i++)
            couleurs[(i, 3)] = ConsoleUi.Accent;

        ConsoleUi.Tableau(
            ["Id", "Parcelle", "Superficie (ha)", "Loyer (FCFA)"],
            parcelles.Select(p => new[]
            {
                p.Id.ToString(),
                p.Nom,
                p.SuperficieHa.ToString(
                    "0.##",
                    CultureInfo.InvariantCulture),
                p.CoutLocation.ToString(
                    "N0",
                    CultureInfo.InvariantCulture)
            }).ToList(),
            couleurs,
            droite: [true, false, true, true]);

        Console.WriteLine();

        ConsoleUi.Panneau(
            "Récapitulatif des loyers",
            ("Nombre de parcelles", parcelles.Count.ToString()),
            ("Total des loyers",
                $"{totalLoyers.ToString("N0", CultureInfo.InvariantCulture)} FCFA"));
    }

    public void AfficherSucces(string message) =>
        ConsoleHelper.AfficherSucces(message);

    public void AfficherErreur(string message) =>
        ConsoleHelper.AfficherErreur(message);

    public void Pause() =>
        ConsoleHelper.Pause();
}
