using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

public class DepenseController
{
    private readonly IDepenseService _service;
    private readonly ICultureService _cultureService;
    private readonly DepenseView _view;

    public DepenseController(IDepenseService service, ICultureService cultureService, DepenseView view)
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
                    case 5: _view.AfficherListe(_service.ListerParCategorie(_view.LireCategorie())); break;
                    case 6: RechercherParPeriode(); break;
                    case 7: AfficherTotaux(); break;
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
        var saisie = _view.SaisirDepense(_cultureService.Lister());
        var cree = _service.Ajouter(saisie);
        _view.AfficherSucces($"Dépense enregistrée (Id {cree.Id}).");
    }

    private void Supprimer()
    {
        _view.AfficherListe(_service.Lister());
        int id = _view.LireId();
        var existante = _service.ObtenirParId(id);

        if (!_view.ConfirmerSuppression(existante)) return;

        _service.Supprimer(id);
        _view.AfficherSucces("Dépense supprimée.");
    }

    private void RechercherParPeriode()
    {
        var (debut, fin) = _view.LirePeriode();
        _view.AfficherListe(_service.ListerParPeriode(debut, fin));
    }

    private void AfficherTotaux()
    {
        int cultureId = _view.LireIdCulture();
        _view.AfficherTotalCulture(cultureId, _service.TotalParCulture(cultureId));
        _view.AfficherTotauxParCategorie(_service.TotalParCategorie());
    }
}
