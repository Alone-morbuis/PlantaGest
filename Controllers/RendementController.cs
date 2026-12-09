using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

/// <summary>
/// Gère les interactions console pour les rendements.
/// </summary>
public sealed class RendementController
{
    private readonly ConsoleView _view;
    private readonly IRendementService _rendements;

    public RendementController(ConsoleView view, IRendementService rendements)
    {
        _view = view;
        _rendements = rendements;
    }

    public void Executer()
    {
        _view.Titre("Rendements");
        _view.Ligne("1. Culture  2. Parcelle  3. Types  4. Classement cultures");

        switch (_view.LireEntier("Choix : "))
        {
            case 1:
                var cid = _view.LireEntier("Id culture : ");
                _view.Ligne($"Rendement : {_rendements.RendementCulture(cid):0.##} kg/ha");
                break;

            case 2:
                var pid = _view.LireEntier("Id parcelle : ");
                _view.Ligne($"Rendement : {_rendements.RendementParcelle(pid):0.##} kg/ha");
                break;

            case 3:
                foreach (var item in _rendements.RendementMoyenParType())
                    _view.Ligne($"{item.Key} : {item.Value:0.##} kg/ha");
                break;

            case 4:
                foreach (var item in _rendements.ClassementCultures())
                    _view.Ligne($"{item.Culture.Nom} : {item.Rendement:0.##} kg/ha");
                break;
        }
    }
}
