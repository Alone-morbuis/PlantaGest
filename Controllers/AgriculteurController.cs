using PlantaGest.Exceptions;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

public class AgriculteurController
{
    private readonly IAgriculteurService _service;
    private readonly AgriculteurView _view;

    public AgriculteurController(IAgriculteurService service, AgriculteurView view)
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
                    case 1: Creer(); break;
                    case 2: _view.AfficherProfil(_service.ObtenirProfil()); break;
                    case 3: Modifier(); break;
                }
            }
            catch (PlantaGestException ex)
            {
                _view.AfficherErreur(ex.Message);
            }

            if (choix != 0) _view.Pause();
        } while (choix != 0);
    }

    private void Creer()
    {
        var saisi = _view.SaisirAgriculteur();
        var cree = _service.Creer(saisi);
        _view.AfficherSucces($"Profil créé : {cree.NomComplet()} (Id {cree.Id}).");
    }

    private void Modifier()
    {
        var actuel = _service.ObtenirProfil();
        if (actuel is null)
        {
            _view.AfficherProfil(null);
            return;
        }

        var modifie = _view.SaisirAgriculteur(actuel);
        _service.Modifier(modifie);
        _view.AfficherSucces("Profil modifié.");
    }
}
