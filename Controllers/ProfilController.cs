using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

/// <summary>
/// Gère les interactions console pour le profil de l'exploitant.
/// </summary>
public sealed class ProfilController
{
    private readonly ConsoleView _view;
    private readonly IAgriculteurService _agriculteur;

    public ProfilController(ConsoleView view, IAgriculteurService agriculteur)
    {
        _view = view;
        _agriculteur = agriculteur;
    }

    public void Executer()
    {
        try
        {
            var a = _agriculteur.Obtenir();
            _view.Titre("Profil exploitant");
            _view.Ligne($"{a.Prenom} {a.Nom} - {a.Telephone} - {a.Localite}");

            if (_view.LireTexte("Modifier ? (o/n) : ").ToLowerInvariant() == "o")
            {
                a.Nom = _view.LireTexte("Nom : ");
                a.Prenom = _view.LireTexte("Prénom : ");
                a.Telephone = _view.LireTexte("Téléphone : ");
                a.Localite = _view.LireTexte("Localité : ");
                _agriculteur.Modifier(a);
            }
        }
        catch (CasEntiteIntrouvableException)
        {
            _agriculteur.Creer(new Agriculteur
            {
                Nom = _view.LireTexte("Nom : "),
                Prenom = _view.LireTexte("Prénom : "),
                Telephone = _view.LireTexte("Téléphone : "),
                Localite = _view.LireTexte("Localité : ")
            });
        }
    }
}
