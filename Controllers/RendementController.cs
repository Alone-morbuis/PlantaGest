using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

public class RendementController
{
    private readonly IRendementService _service;
    private readonly ICultureService _cultureService;
    private readonly IParcelleService _parcelleService;
    private readonly RendementView _view;

    public RendementController(IRendementService service, ICultureService cultureService, IParcelleService parcelleService, RendementView view)
    {
        _service = service;
        _cultureService = cultureService;
        _parcelleService = parcelleService;
        _view = view;
    }

    public void Demarrer()
    {
        int choix;
        do
        {
            choix = _view.AfficherMenu();
            try
            {
                switch (choix)
                {
                    case 1: RendementCulture(); break;
                    case 2: RendementParcelle(); break;
                    case 3: _view.AfficherRendements("Rendement moyen par type de culture", _service.RendementMoyenParType()); break;
                    case 4: _view.AfficherRendements("Classement des cultures par rendement", _service.ClassementCultures()); break;
                    case 5: _view.AfficherRendements("Classement des parcelles par rendement", _service.ClassementParcelles()); break;
                    case 6: _view.AfficherRendements("Rendement par année", _service.RendementParAnnee()); break;
                }
            }
            catch (PlantaGestException ex)
            {
                _view.AfficherErreur(ex.Message);
            }

            if (choix != 0) _view.Pause();
        } while (choix != 0);
    }

    private void RendementCulture()
    {
        int id = _view.LireIdCulture(_cultureService.Lister());
        var rendement = _service.CalculerPourCulture(id);
        _view.AfficherRendements($"Rendement de la culture « {rendement.Libelle} »", new List<Rendement> { rendement });
    }

    private void RendementParcelle()
    {
        int id = _view.LireIdParcelle(_parcelleService.Lister());
        var rendement = _service.CalculerPourParcelle(id);
        _view.AfficherRendements($"Rendement de la parcelle « {rendement.Libelle} »", new List<Rendement> { rendement });
    }
}
