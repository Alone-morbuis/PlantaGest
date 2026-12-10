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

    public RecolteController(ConsoleView view, IRecolteService recoltes)
    {
        _view = view;
        _recoltes = recoltes;
    }

    public void Executer()
    {
        _view.Titre("Récoltes");
        _view.Ligne("1. Ajouter  2. Lister  3. Rechercher  4. Supprimer");

        switch (_view.LireEntier("Choix : "))
        {
            case 1:
                _recoltes.Ajouter(new Recolte
                {
                    CultureId = _view.LireEntier("Id culture : "),
                    Date = _view.LireDate("Date récolte : "),
                    QuantiteKg = _view.LireDouble("Quantité kg : ")
                });
                break;

            case 2:
                foreach (var r in _recoltes.ObtenirToutes())
                    _view.Ligne($"#{r.Id} Culture {r.CultureId} - {r.QuantiteKg} kg - {r.Date:d}");
                break;

            case 3:
                var cultureId = _view.LireEntier("Id culture (0 pour toutes) : ");
                foreach (var r in _recoltes.Rechercher(cultureId == 0 ? null : cultureId))
                    _view.Ligne($"#{r.Id} Culture {r.CultureId} - {r.QuantiteKg} kg - {r.Date:d}");
                break;

            case 4:
                _recoltes.Supprimer(_view.LireEntier("Id récolte : "));
                break;
        }
    }
}
