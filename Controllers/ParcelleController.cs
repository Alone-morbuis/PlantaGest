using PlantaGest.Exceptions;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

public class ParcelleController
{
    private readonly IParcelleService _service;
    private readonly IBailleurService _bailleurService;
    private readonly ParcelleView _view;

    public ParcelleController(IParcelleService service, IBailleurService bailleurService, ParcelleView view)
    {
        _service = service;
        _bailleurService = bailleurService;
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
                    case 3: Modifier(); break;
                    case 4: Supprimer(); break;
                    case 5: _view.AfficherListe(_service.Rechercher(_view.LireMot())); break;
                    case 6: _view.AfficherListe(_service.ListerParStatut(_view.LireStatutFiltre())); break;
                    case 7: AfficherSurfaceDisponible(); break;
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
        var saisie = _view.SaisirParcelle(_bailleurService.Lister());
        var cree = _service.Ajouter(saisie);
        _view.AfficherSucces($"Parcelle ajoutée (Id {cree.Id}).");
    }

    private void Modifier()
    {
        _view.AfficherListe(_service.Lister());
        int id = _view.LireId();
        var existante = _service.ObtenirParId(id);

        var modifiee = _view.SaisirParcelle(_bailleurService.Lister(), existante);
        modifiee.Id = id;
        _service.Modifier(modifiee);
        _view.AfficherSucces("Parcelle modifiée.");
    }

    private void Supprimer()
    {
        _view.AfficherListe(_service.Lister());
        int id = _view.LireId();
        var existante = _service.ObtenirParId(id);

        if (!_view.ConfirmerSuppression(existante)) return;

        _service.Supprimer(id);
        _view.AfficherSucces("Parcelle supprimée.");
    }

    private void AfficherSurfaceDisponible()
    {
        _view.AfficherListe(_service.Lister());
        int id = _view.LireId();
        var parcelle = _service.ObtenirParId(id);

        _view.AfficherSurfaceDisponible(parcelle, _service.SurfaceDisponible(id));
    }
}
