using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

public sealed class MainController
{
    private readonly ConsoleView _view;
    private readonly IAgriculteurService _agriculteur;
    private readonly IBailleurService _bailleurs;
    private readonly IParcelleService _parcelles;
    private readonly ICultureService _cultures;
    private readonly IDepenseService _depenses;
    private readonly IRecolteService _recoltes;
    private readonly IRendementService _rendements;

    public MainController(ConsoleView view, IAgriculteurService agriculteur, IBailleurService bailleurs,
        IParcelleService parcelles, ICultureService cultures, IDepenseService depenses,
        IRecolteService recoltes, IRendementService rendements)
    {
        _view = view;
        _agriculteur = agriculteur;
        _bailleurs = bailleurs;
        _parcelles = parcelles;
        _cultures = cultures;
        _depenses = depenses;
        _recoltes = recoltes;
        _rendements = rendements;
    }

    public void Executer()
    {
        while (true)
        {
            _view.Titre("PLANTAGEST");
            _view.Ligne("1. Profil exploitant");
            _view.Ligne("2. Bailleurs");
            _view.Ligne("3. Parcelles");
            _view.Ligne("4. Cultures");
            _view.Ligne("5. Dépenses");
            _view.Ligne("6. Récoltes");
            _view.Ligne("7. Rendements");
            _view.Ligne("0. Quitter");

            switch (_view.LireEntier("Choix : "))
            {
                case 1: Gerer(() => new ProfilController(_view, _agriculteur).Executer()); break;
                case 2: Gerer(() => new BailleurController(_view, _bailleurs).Executer()); break;
                case 3: Gerer(() => new ParcelleController(_view, _parcelles, _bailleurs).Executer()); break;
                case 4: Gerer(() => new CultureController(_view, _cultures, _parcelles).Executer()); break;
                case 5: Gerer(() => new DepenseController(_view, _depenses, _cultures).Executer()); break;
                case 6: Gerer(() => new RecolteController(_view, _recoltes, _cultures).Executer()); break;
                case 7: Gerer(() => new RendementController(_view, _rendements).Executer()); break;
                case 0: return;
                default: _view.Ligne("Choix invalide."); break;
            }
        }
    }

    private void Gerer(Action action)
    {
        try { action(); }
        catch (Exception ex) when (ex is PlantaGestExceptionMarker || ex is ArgumentException || ex is FormatException)
        { _view.Ligne("Erreur : " + ex.Message); }
        catch (Exception ex) { _view.Ligne("Erreur : " + ex.Message); }
    }

}

// Marqueur utilisé uniquement pour organiser les exceptions métier locales.
public interface PlantaGestExceptionMarker { }
