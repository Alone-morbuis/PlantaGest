
using System.Globalization;

namespace PlantaGest.Views;

/// <summary>
/// Saisies console sécurisées et cohérentes avec le thème PlantaGest.
/// </summary>
public static class ConsoleHelper
{
    private const string FormatDate = "dd/MM/yyyy";

    public static string LireTexte(
        string invite,
        string? defaut = null,
        bool obligatoire = true)
    {
        while (true)
        {
            AfficherInvite(invite, defaut);

            string saisie = (Console.ReadLine() ?? string.Empty).Trim();

            if (saisie.Length > 0)
                return saisie;

            if (!string.IsNullOrEmpty(defaut))
                return defaut;

            if (!obligatoire)
                return string.Empty;

            AfficherErreur("Ce champ est obligatoire.");
        }
    }

    public static int LireEntier(string invite, int? defaut = null) =>
        Lire(invite, defaut,
            s => int.TryParse(
                s,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out int v) ? v : (int?)null,
            "Entrez un nombre entier.");

    public static int LireEntierDans(
        string invite,
        int min,
        int max,
        int? defaut = null)
    {
        while (true)
        {
            int valeur = LireEntier(invite, defaut);

            if (valeur >= min && valeur <= max)
                return valeur;

            AfficherErreur($"Entrez un nombre entre {min} et {max}.");
        }
    }

    public static int LireChoix(int max) =>
        LireEntierDans("Votre choix", 0, max);

    public static double LireDouble(string invite, double? defaut = null) =>
        Lire(invite, defaut,
            s => double.TryParse(
                s.Replace(',', '.'),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double v) ? v : (double?)null,
            "Entrez un nombre (ex. 2.5).");

    public static decimal LireDecimal(string invite, decimal? defaut = null) =>
        Lire(invite, defaut,
            s => decimal.TryParse(
                s.Replace(',', '.'),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal v) ? v : (decimal?)null,
            "Entrez un montant (ex. 50000).");

    public static DateTime LireDate(string invite, DateTime? defaut = null) =>
        Lire(invite, defaut,
            s => DateTime.TryParseExact(
                s,
                FormatDate,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime v) ? v : (DateTime?)null,
            "Date invalide (format jj/mm/aaaa).");

    public static bool Confirmer(string question)
    {
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(question);
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(" (o/n) : ");
            Console.ResetColor();

            string s = (Console.ReadLine() ?? string.Empty)
                .Trim()
                .ToLowerInvariant();

            if (s is "o" or "oui")
                return true;

            if (s is "n" or "non")
                return false;

            AfficherErreur("Répondez par o ou n.");
        }
    }

    public static void AfficherErreur(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("✖ ");
        Console.ResetColor();
        Console.WriteLine(message);
    }

    public static void AfficherSucces(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("✔ ");
        Console.ResetColor();
        Console.WriteLine(message);
    }

    public static void Pause()
    {
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("Appuyez sur Entrée pour continuer...");
        Console.ResetColor();

        Console.ReadLine();
    }

    public static string FormaterDate(DateTime date) =>
        date.ToString(FormatDate);

    private static T Lire<T>(
        string invite,
        T? defaut,
        Func<string, T?> analyser,
        string erreur) where T : struct
    {
        while (true)
        {
            string? affichage = defaut.HasValue
                ? defaut.Value is DateTime d
                    ? d.ToString(FormatDate)
                    : Convert.ToString(
                        defaut.Value,
                        CultureInfo.InvariantCulture) ?? string.Empty
                : null;

            AfficherInvite(invite, affichage);

            string saisie = (Console.ReadLine() ?? string.Empty).Trim();

            if (saisie.Length == 0 && defaut.HasValue)
                return defaut.Value;

            T? resultat = analyser(saisie);

            if (resultat.HasValue)
                return resultat.Value;

            AfficherErreur(erreur);
        }
    }

    private static void AfficherInvite(string invite, string? defaut)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(invite);
        Console.ResetColor();

        if (!string.IsNullOrEmpty(defaut))
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($" [{defaut}]");
            Console.ResetColor();
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write(" : ");
        Console.ResetColor();
    }
}
