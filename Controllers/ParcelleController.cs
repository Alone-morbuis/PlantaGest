using PlantaGest.Models;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

/// <summary>
/// Gère les interactions console pour les parcelles.
/// </summary>
public sealed class ParcelleController
{
    private readonly ConsoleView _view;
    private readonly IParcelleService _parcelles;
    private readonly IBailleurService _bailleurs;

    public ParcelleController(ConsoleView view, IParcelleService parcelles, IBailleurService bailleurs)
    {
        _view = view;
        _parcelles = parcelles;
        _bailleurs = bailleurs;
    }

    public void Executer()
    {
        _view.Titre("Parcelles");
        _view.Ligne("1. Ajouter  2. Lister  3. Rechercher  4. Surface disponible  5. Modifier  6. Supprimer  7. Filtrer");

        switch (_view.LireEntier("Choix : "))
        {
            case 1:
                var statut = _view.LireTexte("Statut (Propre/Louee) : ").Equals("Louee", StringComparison.OrdinalIgnoreCase)
                    ? StatutParcelle.Louee : StatutParcelle.Propre;
                var parcelle = new Parcelle
                {
                    Nom = _view.LireTexte("Nom : "),
                    SuperficieHa = _view.LireDouble("Superficie ha : "),
                    Localisation = _view.LireTexte("Localisation : "),
                    Statut = statut,
                    AgriculteurId = 1
                };
                if (statut == StatutParcelle.Louee)
                {
                    foreach (var b in _bailleurs.ObtenirTous())
                        _view.Ligne($"  #{b.Id} {b.Nom}");
                    parcelle.BailleurId = _view.LireEntier("Id bailleur : ");
                    parcelle.CoutLocation = _view.LireDecimal("Coût location : ");
                }
                _parcelles.Ajouter(parcelle);
                break;

            case 2:
                var nomsBailleurs = _bailleurs.ObtenirTous().ToDictionary(b => b.Id, b => b.Nom);
                foreach (var p in _parcelles.ObtenirToutes())
                {
                    var infoBailleur = p.BailleurId.HasValue && nomsBailleurs.TryGetValue(p.BailleurId.Value, out var nomB)
                        ? $" (Bailleur : {nomB})"
                        : "";
                    _view.Ligne($"#{p.Id} {p.Nom} - {p.SuperficieHa} ha - {p.Statut}{infoBailleur}");
                }
                break;

            case 3:
                foreach (var p in _parcelles.Rechercher(_view.LireTexte("Recherche : ")))
                    _view.Ligne($"#{p.Id} {p.Nom} - {p.Localisation}");
                break;

            case 4:
                var id = _view.LireEntier("Id parcelle : ");
                _view.Ligne($"Surface disponible : {_parcelles.SurfaceDisponible(id):0.##} ha");
                break;

            case 5:
                var idModifier = _view.LireEntier("Id parcelle : ");
                var parcelleModifier = _parcelles.ObtenirToutes().First(p => p.Id == idModifier);
                parcelleModifier.Nom = _view.LireTexte($"Nom ({parcelleModifier.Nom}) : ");
                parcelleModifier.SuperficieHa = _view.LireDouble($"Superficie ({parcelleModifier.SuperficieHa}) : ");
                parcelleModifier.Localisation = _view.LireTexte($"Localisation ({parcelleModifier.Localisation}) : ");
                _parcelles.Modifier(parcelleModifier);
                break;

            case 6:
                _parcelles.Supprimer(_view.LireEntier("Id parcelle : "));
                _view.Ligne("Parcelle supprimée.");
                break;

            case 7:
                var saisieStatut = _view.LireTexte("Statut (Propre/Louee) : ");
                var statutFiltre = saisieStatut.Equals("Louee", StringComparison.OrdinalIgnoreCase)
                    ? StatutParcelle.Louee : StatutParcelle.Propre;
                foreach (var p in _parcelles.Filtrer(statutFiltre))
                    _view.Ligne($"#{p.Id} {p.Nom} - {p.SuperficieHa} ha");
                break;
        }
    }
}
