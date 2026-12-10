using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

public class RecolteController
{
    private readonly IRecolteService _service;
    private readonly ICultureService _cultureService;
    private readonly RecolteView _view;

    public RecolteController(IRecolteService service, ICultureService cultureService, RecolteView view)
    {
        _service = service;
        _cultureService = cultureService;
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
                    case 1: Ajouter(); break;
                    case 2: _view.AfficherListe(_service.Lister()); break;
                    case 3: Supprimer(); break;
                    case 4: _view.AfficherListe(_service.ListerParCulture(_view.LireIdCulture())); break;
                    case 5: RechercherParPeriode(); break;
                }
            }
            catch (PlantaGestException ex)
            {
                _view.AfficherErreur(ex.Message);
            }

            if (choix != 0) _view.Pause();
        } while (choix != 0);
    }

    private void Ajouter()
    {
        var saisie = _view.SaisirRecolte(_cultureService.Lister());
        var cree = _service.Ajouter(saisie);
        _view.AfficherSucces($"Récolte enregistrée (Id {cree.Id}).");
    }

    private void Supprimer()
    {
        _view.AfficherListe(_service.Lister());
        int id = _view.LireId();
        var existante = _service.ObtenirParId(id);

        if (!_view.ConfirmerSuppression(existante)) return;

        _service.Supprimer(id);
        _view.AfficherSucces("Récolte supprimée.");
    }

    private void RechercherParPeriode()
    {
        var (debut, fin) = _view.LirePeriode();
        _view.AfficherListe(_service.ListerParPeriode(debut, fin));
    }
}
