using PlantaGest.Models;

namespace PlantaGest.Views;

public class DepenseView
{
    public int AfficherMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== DÉPENSES ===");
        Console.WriteLine("1. Enregistrer une dépense");
        Console.WriteLine("2. Lister les dépenses");
        Console.WriteLine("3. Supprimer une dépense");
        Console.WriteLine("4. Rechercher par culture");
        Console.WriteLine("5. Rechercher par catégorie");
        Console.WriteLine("6. Rechercher par période");
        Console.WriteLine("7. Totaux (par culture et par catégorie)");
        Console.WriteLine("0. Retour");
        return ConsoleHelper.LireChoix(7);
    }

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
        Console.WriteLine("Catégories :");
        for (int i = 0; i < valeurs.Length; i++)
            Console.WriteLine($"  {i + 1} - {valeurs[i]}");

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
            Console.WriteLine("Aucune dépense.");
            return;
        }

        Console.WriteLine($"{"Id",-5}{"Culture",-9}{"Catégorie",-13}{"Description",-24}{"Montant",-12}{"Date",-12}");
        Console.WriteLine(new string('-', 75));
        foreach (var d in depenses)
            Console.WriteLine($"{d.Id,-5}{d.CultureId,-9}{d.Categorie,-13}{d.Description,-24}{d.Montant,-12}{ConsoleHelper.FormaterDate(d.Date),-12}");
    }

    public void AfficherTotalCulture(int cultureId, decimal total)
    {
        Console.WriteLine();
        Console.WriteLine($"Total des dépenses de la culture {cultureId} : {total} FCFA");
    }

    public void AfficherTotauxParCategorie(Dictionary<CategorieDepense, decimal> totaux)
    {
        Console.WriteLine();
        Console.WriteLine("Total des dépenses par catégorie :");
        foreach (var (categorie, montant) in totaux.OrderByDescending(t => t.Value))
            Console.WriteLine($"  {categorie,-13}{montant} FCFA");
        Console.WriteLine($"  {"TOTAL",-13}{totaux.Values.Sum()} FCFA");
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
            Console.WriteLine($"  {c.Id} - {c.Nom} (parcelle {c.ParcelleId})");
    }

    public void AfficherSucces(string message) => ConsoleHelper.AfficherSucces(message);
    public void AfficherErreur(string message) => ConsoleHelper.AfficherErreur(message);
    public void Pause() => ConsoleHelper.Pause();
}
