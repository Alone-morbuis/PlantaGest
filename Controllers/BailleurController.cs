using PlantaGest.Models;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

/// <summary>
/// Gère les interactions console pour les bailleurs.
/// </summary>
public sealed class BailleurController
{
    private readonly ConsoleView _view;
    private readonly IBailleurService _bailleurs;

    public BailleurController(ConsoleView view, IBailleurService bailleurs)
    {
        _view = view;
        _bailleurs = bailleurs;
    }

    public void Executer()
    {
        _view.Titre("Bailleurs");
        _view.Ligne("1. Ajouter  2. Lister  3. Rechercher  4. Modifier  5. Supprimer  6. Parcelles/loyers");

        switch (_view.LireEntier("Choix : "))
        {
            case 1:
                _bailleurs.Ajouter(new Bailleur
                {
                    Nom = _view.LireTexte("Nom : "),
                    Telephone = _view.LireTexte("Téléphone : ")
                });
                break;

            case 2:
                foreach (var b in _bailleurs.ObtenirTous())
                    _view.Ligne($"#{b.Id} {b.Nom} - {b.Telephone}");
                break;

            case 3:
                foreach (var b in _bailleurs.Rechercher(_view.LireTexte("Nom à rechercher : ")))
                    _view.Ligne($"#{b.Id} {b.Nom} - {b.Telephone}");
                break;

            case 4:
                var idModifier = _view.LireEntier("Id bailleur : ");
                var bailleur = _bailleurs.Obtenir(idModifier);
                bailleur.Nom = _view.LireTexte($"Nom ({bailleur.Nom}) : ");
                bailleur.Telephone = _view.LireTexte($"Téléphone ({bailleur.Telephone}) : ");
                _bailleurs.Modifier(bailleur);
                break;

            case 5:
                _bailleurs.Supprimer(_view.LireEntier("Id bailleur : "));
                _view.Ligne("Bailleur supprimé.");
                break;

            case 6:
                var idDetail = _view.LireEntier("Id bailleur : ");
                foreach (var p in _bailleurs.ObtenirParcelles(idDetail))
                    _view.Ligne($"#{p.Id} {p.Nom} - loyer {p.CoutLocation:C}");
                _view.Ligne($"Total des loyers : {_bailleurs.ObtenirTotalLoyers(idDetail):C}");
                break;
        }
    }
}
