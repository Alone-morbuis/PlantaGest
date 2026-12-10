using PlantaGest.Models;

namespace PlantaGest.Views;

public class AgriculteurView
{
    public int AfficherMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== PROFIL DE L'EXPLOITANT ===");
        Console.WriteLine("1. Créer le profil");
        Console.WriteLine("2. Consulter le profil");
        Console.WriteLine("3. Modifier le profil");
        Console.WriteLine("0. Retour");
        return ConsoleHelper.LireChoix(3);
    }

    /// <summary>Saisie du profil. Si <paramref name="existant"/> est fourni, Entrée garde la valeur actuelle.</summary>
    public Agriculteur SaisirAgriculteur(Agriculteur? existant = null) => new()
    {
        Nom = ConsoleHelper.LireTexte("Nom", existant?.Nom),
        Prenom = ConsoleHelper.LireTexte("Prénom", existant?.Prenom, obligatoire: false),
        Telephone = ConsoleHelper.LireTexte("Téléphone", existant?.Telephone, obligatoire: false),
        Localite = ConsoleHelper.LireTexte("Localité", existant?.Localite, obligatoire: false)
    };

    public void AfficherProfil(Agriculteur? a)
    {
        Console.WriteLine();
        if (a is null)
        {
            Console.WriteLine("Aucun profil enregistré. Créez-le avec l'option 1.");
            return;
        }

        Console.WriteLine($"Id            : {a.Id}");
        Console.WriteLine($"Nom complet   : {a.NomComplet()}");
        Console.WriteLine($"Téléphone     : {a.Telephone}");
        Console.WriteLine($"Localité      : {a.Localite}");
        Console.WriteLine($"Inscrit le    : {ConsoleHelper.FormaterDate(a.DateInscription)}");
    }

    public void AfficherSucces(string message) => ConsoleHelper.AfficherSucces(message);
    public void AfficherErreur(string message) => ConsoleHelper.AfficherErreur(message);
    public void Pause() => ConsoleHelper.Pause();
}
