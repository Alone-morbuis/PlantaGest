namespace PlantaGest.Views;

public sealed class ConsoleView
{
    public void Titre(string texte)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {texte} ===");
    }

    public void Ligne(string texte) => Console.WriteLine(texte);

    public string LireTexte(string invitation)
    {
        Console.Write(invitation);
        return Console.ReadLine()?.Trim() ?? "";
    }

    public int LireEntier(string invitation)
    {
        while (true)
        {
            Console.Write(invitation);
            if (int.TryParse(Console.ReadLine(), out var valeur)) return valeur;
            Console.WriteLine("Saisie invalide : veuillez entrer un nombre entier.");
        }
    }

    public double LireDouble(string invitation)
    {
        while (true)
        {
            Console.Write(invitation);
            if (double.TryParse(Console.ReadLine(), out var valeur)) return valeur;
            Console.WriteLine("Saisie invalide : veuillez entrer un nombre.");
        }
    }

    public decimal LireDecimal(string invitation)
    {
        while (true)
        {
            Console.Write(invitation);
            if (decimal.TryParse(Console.ReadLine(), out var valeur)) return valeur;
            Console.WriteLine("Saisie invalide : veuillez entrer un montant.");
        }
    }

    public DateTime LireDate(string invitation)
    {
        while (true)
        {
            Console.Write(invitation);
            if (DateTime.TryParse(Console.ReadLine(), out var valeur)) return valeur;
            Console.WriteLine("Saisie invalide : utilisez le format jour/mois/année.");
        }
    }

    public void Pause() { Console.WriteLine("Appuyez sur Entrée pour continuer..."); Console.ReadLine(); }
}
