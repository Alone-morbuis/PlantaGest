
namespace PlantaGest.Views;

/// <summary>
/// Présentation cohérente de l'interface console de PlantaGest.
/// Les couleurs sont centralisées ici pour faciliter le changement de thème.
/// </summary>
public static class ConsoleUi
{
    public static ConsoleColor Primaire => ConsoleColor.Green;
    public static ConsoleColor Accent => ConsoleColor.Yellow;
    public static ConsoleColor InfoCouleur => ConsoleColor.Cyan;
    public static ConsoleColor Erreur => ConsoleColor.Red;
    public static ConsoleColor Secondaire => ConsoleColor.DarkGray;

    public static void Banniere()
    {
        Console.ForegroundColor = Primaire;
        Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║   ██████╗ ██╗      █████╗ ███╗   ██╗████████╗ █████╗         ║");
        Console.WriteLine("║   ██╔══██╗██║     ██╔══██╗████╗  ██║╚══██╔══╝██╔══██╗        ║");
        Console.WriteLine("║   ██████╔╝██║     ███████║██╔██╗ ██║   ██║   ███████║        ║");
        Console.WriteLine("║   ██╔═══╝ ██║     ██╔══██║██║╚██╗██║   ██║   ██╔══██║        ║");
        Console.WriteLine("║   ██║     ███████╗██║  ██║██║ ╚████║   ██║   ██║  ██║        ║");
        Console.WriteLine("║   ╚═╝     ╚══════╝╚═╝  ╚═╝╚═╝  ╚═══╝   ╚═╝   ╚═╝  ╚═╝        ║");
        Console.WriteLine("║                      GESTION AGRICOLE                        ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
    }

    public static int Menu(string titre, IReadOnlyList<string> items, string optionSortie = "Retour")
    {
        Console.WriteLine();

        int largeur = Math.Clamp(
            Math.Max(titre.Length + 6, items.Select(x => x.Length).DefaultIfEmpty(0).Max() + 10),
            34, 76);

        string bord = "╔" + new string('═', largeur - 2) + "╗";

        Console.ForegroundColor = Primaire;
        Console.WriteLine(bord);
        EcrireCadre($"  {titre.ToUpperInvariant()}", largeur);
        Console.WriteLine("╠" + new string('═', largeur - 2) + "╣");
        Console.ResetColor();

        for (int i = 0; i < items.Count; i++)
        {
            Console.ForegroundColor = Accent;
            Console.Write($"║  {i + 1,2}. ");
            Console.ResetColor();

            Console.WriteLine(
                Ajuster(items[i], largeur - 9).PadRight(largeur - 9) + " ║");
        }

        Console.ForegroundColor = Secondaire;
        Console.Write("║   0. ");
        Console.ResetColor();

        Console.WriteLine(
            Ajuster(optionSortie, largeur - 9).PadRight(largeur - 9) + " ║");

        Console.ForegroundColor = Primaire;
        Console.WriteLine("╚" + new string('═', largeur - 2) + "╝");
        Console.ResetColor();

        return ConsoleHelper.LireChoix(items.Count);
    }

    public static void TitreSection(string titre)
    {
        Console.WriteLine();
        Console.ForegroundColor = Primaire;
        Console.WriteLine($"── {titre} " + new string('─', Math.Max(3, 52 - titre.Length)));
        Console.ResetColor();
    }

    public static void Tableau(
        IReadOnlyList<string> entetes,
        IReadOnlyList<string[]> lignes,
        Dictionary<(int, int), ConsoleColor>? couleurs = null,
        bool[]? droite = null)
    {
        if (entetes.Count == 0) return;

        int colonnes = entetes.Count;
        int[] largeurs = new int[colonnes];

        int largeurConsole;
        try
        {
            largeurConsole = Console.WindowWidth;
        }
        catch
        {
            largeurConsole = 120;
        }

        int largeurDisponible = Math.Max(
            colonnes * 6,
            Math.Min(largeurConsole - 2, 150));

        int largeurCible = Math.Max(
            5, (largeurDisponible - (colonnes + 1)) / colonnes);

        for (int c = 0; c < colonnes; c++)
        {
            int max = entetes[c].Length;

            foreach (var ligne in lignes)
            {
                if (c < ligne.Length)
                    max = Math.Max(max, ligne[c]?.Length ?? 0);
            }

            largeurs[c] = Math.Clamp(
                max,
                Math.Min(8, largeurCible),
                Math.Max(8, largeurCible));
        }

        while (largeurs.Sum() + colonnes * 3 + 1 > largeurDisponible
               && largeurs.Max() > 6)
        {
            int index = Array.IndexOf(largeurs, largeurs.Max());
            largeurs[index]--;
        }

        void Bord(char gauche, char milieu, char droiteChar)
        {
            Console.Write(gauche);

            for (int c = 0; c < colonnes; c++)
            {
                Console.Write(new string('─', largeurs[c] + 2));
                Console.Write(c == colonnes - 1 ? droiteChar : milieu);
            }

            Console.WriteLine();
        }

        void Cellule(string? valeur, int c, ConsoleColor? couleur = null)
        {
            string texte = Ajuster(valeur ?? "", largeurs[c]);

            Console.Write(' ');

            if (couleur.HasValue)
                Console.ForegroundColor = couleur.Value;

            Console.Write(
                droite is not null && c < droite.Length && droite[c]
                    ? texte.PadLeft(largeurs[c])
                    : texte.PadRight(largeurs[c]));

            Console.ResetColor();
            Console.Write(' ');
            Console.Write('│');
        }

        Bord('┌', '┬', '┐');

        Console.Write('│');

        for (int c = 0; c < colonnes; c++)
            Cellule(entetes[c], c, ConsoleColor.White);

        Console.WriteLine();
        Bord('├', '┼', '┤');

        for (int r = 0; r < lignes.Count; r++)
        {
            Console.Write('│');

            for (int c = 0; c < colonnes; c++)
            {
                ConsoleColor couleur = default;

                bool couleurPresente =
                    couleurs is not null &&
                    couleurs.TryGetValue((r, c), out couleur);

                Cellule(
                    c < lignes[r].Length ? lignes[r][c] : "",
                    c,
                    couleurPresente ? couleur : null);
            }

            Console.WriteLine();
        }

        Bord('└', '┴', '┘');
    }

    public static void Panneau(
        string titre,
        params (string Etiquette, string Valeur)[] elements)
    {
        int largeur = Math.Clamp(
            Math.Max(
                titre.Length,
                elements.Select(e => e.Etiquette.Length + e.Valeur.Length + 5)
                    .DefaultIfEmpty(0).Max()) + 4,
            36, 90);

        Console.ForegroundColor = Primaire;
        Console.WriteLine("╔" + new string('═', largeur - 2) + "╗");

        EcrireCadre($" {titre}", largeur);

        Console.WriteLine("╠" + new string('═', largeur - 2) + "╣");
        Console.ResetColor();

        foreach (var (etiquette, valeur) in elements)
        {
            string ligne = $"{etiquette} : {valeur}";
            EcrireCadre(ligne, largeur);
        }

        Console.ForegroundColor = Primaire;
        Console.WriteLine("╚" + new string('═', largeur - 2) + "╝");
        Console.ResetColor();
    }

    public static void Succes(string message) =>
        Message("✔", message, ConsoleColor.Green);

    public static void Info(string message) =>
        Message("ℹ", message, InfoCouleur);

    public static void Avertissement(string message) =>
        Message("⚠", message, Accent);

    public static void Separation() =>
        Console.WriteLine(new string('─', 60));

    private static void Message(
        string symbole,
        string message,
        ConsoleColor couleur)
    {
        Console.ForegroundColor = couleur;
        Console.Write($"{symbole} ");
        Console.ResetColor();
        Console.WriteLine(message);
    }

    private static string Ajuster(string texte, int largeur)
    {
        texte = texte.Replace("\r", " ").Replace("\n", " ");

        if (texte.Length <= largeur)
            return texte;

        return largeur <= 1
            ? "…"
            : texte[..(largeur - 1)] + "…";
    }

    private static void EcrireCadre(string texte, int largeur)
    {
        string contenu = Ajuster(texte, largeur - 4)
            .PadRight(largeur - 4);

        Console.WriteLine($"║ {contenu} ║");
    }
}
