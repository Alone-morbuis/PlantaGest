
using PlantaGest.Models;

namespace PlantaGest.Views;

public class AgriculteurView
{
    public int AfficherMenu() =>
        ConsoleUi.Menu("Profil de l'exploitant",
        [
            "Créer le profil",
            "Consulter le profil",
            "Modifier le profil"
        ]);

    /// <summary>
    /// Saisie du profil. Lors d'une modification,
    /// Entrée conserve la valeur actuelle.
    /// </summary>
    public Agriculteur SaisirAgriculteur(Agriculteur? existant = null) => new()
    {
        Nom = ConsoleHelper.LireTexte("Nom", existant?.Nom),

        Prenom = ConsoleHelper.LireTexte(
            "Prénom",
            existant?.Prenom,
            obligatoire: false),

        Telephone = ConsoleHelper.LireTexte(
            "Téléphone",
            existant?.Telephone,
            obligatoire: false),

        Localite = ConsoleHelper.LireTexte(
            "Localité",
            existant?.Localite,
            obligatoire: false)
    };

    public void AfficherProfil(Agriculteur? a)
    {
        Console.WriteLine();

        if (a is null)
        {
            ConsoleUi.Avertissement(
                "Aucun profil enregistré. Créez-le avec l'option 1.");

            return;
        }

        ConsoleUi.Panneau(
            "Profil de l'exploitant",
            ("Identifiant", a.Id.ToString()),
            ("Nom complet", a.NomComplet()),
            ("Téléphone",
                string.IsNullOrWhiteSpace(a.Telephone)
                    ? "—" : a.Telephone),
            ("Localité",
                string.IsNullOrWhiteSpace(a.Localite)
                    ? "—" : a.Localite),
            ("Date d'inscription",
                ConsoleHelper.FormaterDate(a.DateInscription)));
    }

    public void AfficherSucces(string message) =>
        ConsoleHelper.AfficherSucces(message);

    public void AfficherErreur(string message) =>
        ConsoleHelper.AfficherErreur(message);

    public void Pause() =>
        ConsoleHelper.Pause();
}
