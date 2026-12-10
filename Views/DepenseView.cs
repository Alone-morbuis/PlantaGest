using PlantaGest.Models;

namespace PlantaGest.Views;

public class DepenseView
{
    public int AfficherMenu() =>
        ConsoleUi.Menu("Dépenses",
        [
            "Enregistrer une dépense",
            "Lister les dépenses",
            "Supprimer une dépense",
            "Rechercher par culture",
            "Rechercher par catégorie",
            "Rechercher par période",
            "Totaux (par culture et par catégorie)",
        ]);

    public Depense SaisirDepense(List<Culture> cultures)
    {
        AfficherCultures(cultures);
        return new Depense
        {
            CultureId = ConsoleHelper.LireEntier("Id de la culture"),
            Categorie = LireCategorie(),
            Description = ConsoleHelper.LireTexte("Description", obligatoire: false),
            Montant = ConsoleHelper.LireDecimal("Montant (FCFA)"),
            Date = ConsoleHelper.LireDate("Date (jj/mm/aaaa)", DateTime.Today)
        };
    }

    public CategorieDepense LireCategorie()
    {
        var valeurs = Enum.GetValues<CategorieDepense>();
        ConsoleUi.Info("Catégories :");
        for (int i = 0; i < valeurs.Length; i++)
            Console.WriteLine($"  {i + 1}. {valeurs[i]}");

        int choix = ConsoleHelper.LireEntierDans("Catégorie", 1, valeurs.Length);
        return valeurs[choix - 1];
    }

    public int LireId() => ConsoleHelper.LireEntier("Id de la dépense");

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

    public bool ConfirmerSuppression(Depense d) =>
        ConsoleHelper.Confirmer($"Supprimer la dépense n° {d.Id} ({d.Montant} FCFA) ?");

    public void AfficherListe(List<Depense> depenses)
    {
        Console.WriteLine();
        if (depenses.Count == 0)
        {
            ConsoleUi.Avertissement("Aucune dépense enregistrée.");
            return;
        }

        ConsoleUi.TitreSection($"Liste des dépenses ({depenses.Count})");

        var couleurs = new Dictionary<(int, int), ConsoleColor>();
        for (int i = 0; i < depenses.Count; i++)
            couleurs[(i, 4)] = ConsoleUi.Accent;

        ConsoleUi.Tableau(
            ["Id", "Culture", "Catégorie", "Description", "Montant (FCFA)", "Date"],
            depenses.Select(d => new[]
            {
                d.Id.ToString(),
                d.CultureId.ToString(),
                d.Categorie.ToString(),
                string.IsNullOrEmpty(d.Description) ? "—" : d.Description,
                d.Montant.ToString("N0", System.Globalization.CultureInfo.InvariantCulture),
                ConsoleHelper.FormaterDate(d.Date)
            }).ToList(),
            couleurs,
            droite: [true, true, false, false, true, false]);
    }

    public void AfficherTotalCulture(int cultureId, decimal total)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleUi.Accent;
        Console.WriteLine($"Total des dépenses de la culture {cultureId} : {total:N0} FCFA");
        Console.ResetColor();
    }

    public void AfficherTotauxParCategorie(Dictionary<CategorieDepense, decimal> totaux)
    {
        Console.WriteLine();
        if (totaux.Count == 0)
        {
            ConsoleUi.Avertissement("Aucune dépense à totaliser.");
            return;
        }

        ConsoleUi.TitreSection("Dépenses par catégorie");
        ConsoleUi.Tableau(
            ["Catégorie", "Montant (FCFA)"],
            totaux.OrderByDescending(t => t.Value)
                  .Select(t => new[]
                  {
                      t.Key.ToString(),
                      t.Value.ToString("N0", System.Globalization.CultureInfo.InvariantCulture)
                  }).ToList(),
            droite: [false, true]);

        Console.ForegroundColor = ConsoleUi.Accent;
        Console.WriteLine($"  TOTAL : {totaux.Values.Sum():N0} FCFA");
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
            ["Id", "Culture", "Parcelle"],
            cultures.Select(c => new[]
            {
                c.Id.ToString(),
                c.Nom,
                c.ParcelleId.ToString()
            }).ToList(),
            droite: [true, false, true]);
    }

    public void AfficherSucces(string message) => ConsoleHelper.AfficherSucces(message);
    public void AfficherErreur(string message) => ConsoleHelper.AfficherErreur(message);
    public void Pause() => ConsoleHelper.Pause();
}
