using PlantaGest.Exceptions;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

public class CultureController
{
    private readonly ICultureService _service;
    private readonly IParcelleService _parcelleService;
    private readonly CultureView _view;

    public CultureController(ICultureService service, IParcelleService parcelleService, CultureView view)
    {
        _service = service;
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
                    case 1: Ajouter(); break;
                    case 2: _view.AfficherListe(_service.Lister()); break;
                    case 3: Modifier(); break;
                    case 4: Supprimer(); break;
                    case 5: _view.AfficherListe(_service.RechercherParNom(_view.LireMot())); break;
                    case 6: _view.AfficherListe(_service.ListerParParcelle(_view.LireIdParcelle())); break;
                    case 7: AfficherDateRecolte(); break;
                    case 8: _view.AfficherPretes(_service.ListerPretes(7)); break;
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
        var saisie = _view.SaisirCulture(_parcelleService.Lister());
        var cree = _service.Ajouter(saisie);
        _view.AfficherSucces($"Culture ajoutée (Id {cree.Id}). Récolte prévue le {ConsoleHelper.FormaterDate(cree.DateRecoltePrevue())}.");
    }

    private void Modifier()
    {
        _view.AfficherListe(_service.Lister());
        int id = _view.LireId();
        var existante = _service.ObtenirParId(id);

        var modifiee = _view.SaisirCulture(_parcelleService.Lister(), existante);
        modifiee.Id = id;
        _service.Modifier(modifiee);
        _view.AfficherSucces("Culture modifiée.");
    }

    private void Supprimer()
    {
        _view.AfficherListe(_service.Lister());
        int id = _view.LireId();
        var existante = _service.ObtenirParId(id);

        if (!_view.ConfirmerSuppression(existante)) return;

        _service.Supprimer(id);
        _view.AfficherSucces("Culture supprimée.");
    }

    private void AfficherDateRecolte()
    {
        _view.AfficherListe(_service.Lister());
        int id = _view.LireId();
        _view.AfficherDateRecolte(_service.ObtenirParId(id));
    }
}
