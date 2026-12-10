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
    private readonly IParcelleService _parcelles;

    public CultureController(ConsoleView view, ICultureService cultures, IParcelleService parcelles)
    {
        _view = view;
        _cultures = cultures;
        _parcelles = parcelles;
    }

    public void Executer()
    {
        _view.Titre("Cultures");
        _view.Ligne("1. Ajouter  2. Lister  3. Prêtes à récolter  4. Rechercher  5. Modifier  6. Supprimer");

        var nomsParcelles = _parcelles.ObtenirToutes().ToDictionary(p => p.Id, p => p.Nom);

        switch (_view.LireEntier("Choix : "))
        {
            case 1:
                foreach (var p in _parcelles.ObtenirToutes())
                    _view.Ligne($"  #{p.Id} {p.Nom} (dispo : {_parcelles.SurfaceDisponible(p.Id):0.##} ha)");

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
                {
                    var nomP = nomsParcelles.GetValueOrDefault(c.ParcelleId, $"Parcelle #{c.ParcelleId}");
                    _view.Ligne($"#{c.Id} {c.Nom} ({nomP}) - {c.Statut} - récolte prévue {c.DateRecoltePrevue:d}");
                }
                break;

            case 3:
                foreach (var c in _cultures.PretesARecolter())
                {
                    var nomP = nomsParcelles.GetValueOrDefault(c.ParcelleId, $"Parcelle #{c.ParcelleId}");
                    _view.Ligne($"#{c.Id} {c.Nom} ({nomP}) - prévue {c.DateRecoltePrevue:d}");
                }
                break;

            case 4:
                foreach (var c in _cultures.Rechercher(_view.LireTexte("Nom ou partie du nom : ")))
                {
                    var nomP = nomsParcelles.GetValueOrDefault(c.ParcelleId, $"Parcelle #{c.ParcelleId}");
                    _view.Ligne($"#{c.Id} {c.Nom} - {nomP}");
                }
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
