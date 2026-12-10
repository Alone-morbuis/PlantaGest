using PlantaGest.Models;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

/// <summary>
/// Gère les interactions console pour les cultures.
/// </summary>
public sealed class CultureController
{
    private readonly ConsoleView _view;
    private readonly ICultureService _cultures;

    public CultureController(ConsoleView view, ICultureService cultures)
    {
        _view = view;
        _cultures = cultures;
    }

    public void Executer()
    {
        _view.Titre("Cultures");
        _view.Ligne("1. Ajouter  2. Lister  3. Prêtes à récolter  4. Rechercher  5. Modifier  6. Supprimer");

        switch (_view.LireEntier("Choix : "))
        {
            case 1:
                _cultures.Ajouter(new Culture
                {
                    ParcelleId = _view.LireEntier("Id parcelle : "),
                    Nom = _view.LireTexte("Nom : "),
                    SuperficieOccupeeHa = _view.LireDouble("Surface occupée ha : "),
                    DateSemis = _view.LireDate("Date de semis : "),
                    CycleJours = _view.LireEntier("Cycle en jours : ")
                });
                break;

            case 2:
                foreach (var c in _cultures.ObtenirToutes())
                    _view.Ligne($"#{c.Id} {c.Nom} - {c.Statut} - récolte prévue {c.DateRecoltePrevue:d}");
                break;

            case 3:
                foreach (var c in _cultures.PretesARecolter())
                    _view.Ligne($"#{c.Id} {c.Nom} - prévue {c.DateRecoltePrevue:d}");
                break;

            case 4:
                foreach (var c in _cultures.Rechercher(_view.LireTexte("Nom ou partie du nom : ")))
                    _view.Ligne($"#{c.Id} {c.Nom} - parcelle {c.ParcelleId}");
                break;

            case 5:
                var idModifier = _view.LireEntier("Id culture : ");
                var culture = _cultures.Obtenir(idModifier);
                culture.Nom = _view.LireTexte($"Nom ({culture.Nom}) : ");
                culture.SuperficieOccupeeHa = _view.LireDouble($"Surface ({culture.SuperficieOccupeeHa}) : ");
                culture.CycleJours = _view.LireEntier($"Cycle ({culture.CycleJours}) : ");
                _cultures.Modifier(culture);
                break;

            case 6:
                _cultures.Supprimer(_view.LireEntier("Id culture : "));
                _view.Ligne("Culture supprimée.");
                break;
        }
    }
}
