using PlantaGest.Models;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

/// <summary>
/// Gère les interactions console pour les récoltes.
/// </summary>
public sealed class RecolteController
{
    private readonly ConsoleView _view;
    private readonly IRecolteService _recoltes;
    private readonly ICultureService _cultures;

    public RecolteController(ConsoleView view, IRecolteService recoltes, ICultureService cultures)
    {
        _view = view;
        _recoltes = recoltes;
        _cultures = cultures;
    }

    public void Executer()
    {
        _view.Titre("Récoltes");
        _view.Ligne("1. Ajouter  2. Lister  3. Rechercher  4. Supprimer");

        var nomsCultures = _cultures.ObtenirToutes().ToDictionary(c => c.Id, c => c.Nom);

        switch (_view.LireEntier("Choix : "))
        {
            case 1:
                foreach (var c in _cultures.ObtenirToutes())
                    _view.Ligne($"  #{c.Id} {c.Nom}");

                _recoltes.Ajouter(new Recolte
                {
                    CultureId = _view.LireEntier("Id culture : "),
                    Date = _view.LireDate("Date récolte : "),
                    QuantiteKg = _view.LireDouble("Quantité kg : ")
                });
                break;

            case 2:
                foreach (var r in _recoltes.ObtenirToutes())
                {
                    var nomC = nomsCultures.GetValueOrDefault(r.CultureId, $"Culture #{r.CultureId}");
                    _view.Ligne($"#{r.Id} {nomC} - {r.QuantiteKg} kg - {r.Date:d}");
                }
                break;

            case 3:
                var cultureId = _view.LireEntier("Id culture (0 pour toutes) : ");
                foreach (var r in _recoltes.Rechercher(cultureId == 0 ? null : cultureId))
                {
                    var nomC = nomsCultures.GetValueOrDefault(r.CultureId, $"Culture #{r.CultureId}");
                    _view.Ligne($"#{r.Id} {nomC} - {r.QuantiteKg} kg - {r.Date:d}");
                }
                break;

            case 4:
                _recoltes.Supprimer(_view.LireEntier("Id récolte : "));
                break;
        }
    }
}
