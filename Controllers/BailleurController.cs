using PlantaGest.Exceptions;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

public class BailleurController
{
    private readonly IBailleurService _service;
    private readonly BailleurView _view;

    public BailleurController(IBailleurService service, BailleurView view)
    {
        _service = service;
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
                    case 6: AfficherParcellesEtLoyers(); break;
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
        var cree = _service.Ajouter(_view.SaisirBailleur());
        _view.AfficherSucces($"Bailleur ajouté (Id {cree.Id}).");
    }

    private void Modifier()
    {
        _view.AfficherListe(_service.Lister());
        int id = _view.LireId();
        var existant = _service.ObtenirParId(id);

        var modifie = _view.SaisirBailleur(existant);
        modifie.Id = id;
        _service.Modifier(modifie);
        _view.AfficherSucces("Bailleur modifié.");
    }

    private void Supprimer()
    {
        _view.AfficherListe(_service.Lister());
        int id = _view.LireId();
        var existant = _service.ObtenirParId(id);

        if (!_view.ConfirmerSuppression(existant)) return;

        _service.Supprimer(id);
        _view.AfficherSucces("Bailleur supprimé.");
    }

    private void AfficherParcellesEtLoyers()
    {
        _view.AfficherListe(_service.Lister());
        int id = _view.LireId();
        var bailleur = _service.ObtenirParId(id);

        _view.AfficherParcellesEtLoyers(bailleur, _service.ParcellesDuBailleur(id), _service.TotalLoyers(id));
    }
}
