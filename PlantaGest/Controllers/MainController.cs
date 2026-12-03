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
                case 1: Profil(); break;
                case 2: Bailleurs(); break;
                case 3: Parcelles(); break;
                case 4: Cultures(); break;
                case 5: Depenses(); break;
                case 6: Recoltes(); break;
                case 7: Rendements(); break;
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

    private void Profil() => Gerer(() =>
    {
        try
        {
            var a = _agriculteur.Obtenir();
            _view.Titre("Profil exploitant");
            _view.Ligne($"{a.Prenom} {a.Nom} - {a.Telephone} - {a.Localite}");
            if (_view.LireTexte("Modifier ? (o/n) : ").ToLowerInvariant() == "o")
            {
                a.Nom = _view.LireTexte("Nom : ");
                a.Prenom = _view.LireTexte("Prénom : ");
                a.Telephone = _view.LireTexte("Téléphone : ");
                a.Localite = _view.LireTexte("Localité : ");
                _agriculteur.Modifier(a);
            }
        }
        catch (CasEntiteIntrouvableException)
        {
            _agriculteur.Creer(new Agriculteur
            {
                Nom = _view.LireTexte("Nom : "),
                Prenom = _view.LireTexte("Prénom : "),
                Telephone = _view.LireTexte("Téléphone : "),
                Localite = _view.LireTexte("Localité : ")
            });
        }
    });

    private void Bailleurs() => Gerer(() =>
    {
        _view.Titre("Bailleurs");
        _view.Ligne("1. Ajouter  2. Lister  3. Rechercher  4. Modifier  5. Supprimer  6. Parcelles/loyers");
        switch (_view.LireEntier("Choix : "))
        {
            case 1:
                _bailleurs.Ajouter(new Bailleur { Nom = _view.LireTexte("Nom : "), Telephone = _view.LireTexte("Téléphone : ") });
                break;
            case 2:
                foreach (var b in _bailleurs.ObtenirTous()) _view.Ligne($"#{b.Id} {b.Nom} - {b.Telephone}");
                break;
            case 3:
                foreach (var b in _bailleurs.Rechercher(_view.LireTexte("Nom à rechercher : "))) _view.Ligne($"#{b.Id} {b.Nom} - {b.Telephone}");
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
                foreach (var p in _bailleurs.ObtenirParcelles(idDetail)) _view.Ligne($"#{p.Id} {p.Nom} - loyer {p.CoutLocation:C}");
                _view.Ligne($"Total des loyers : {_bailleurs.ObtenirTotalLoyers(idDetail):C}");
                break;
        }
    });

    private void Parcelles() => Gerer(() =>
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
                    Nom = _view.LireTexte("Nom : "), SuperficieHa = _view.LireDouble("Superficie ha : "),
                    Localisation = _view.LireTexte("Localisation : "), Statut = statut,
                    AgriculteurId = 1
                };
                if (statut == StatutParcelle.Louee)
                {
                    parcelle.BailleurId = _view.LireEntier("Id bailleur : ");
                    parcelle.CoutLocation = _view.LireDecimal("Coût location : ");
                }
                _parcelles.Ajouter(parcelle);
                break;
            case 2:
                foreach (var p in _parcelles.ObtenirToutes()) _view.Ligne($"#{p.Id} {p.Nom} - {p.SuperficieHa} ha - {p.Statut}");
                break;
            case 3:
                foreach (var p in _parcelles.Rechercher(_view.LireTexte("Recherche : "))) _view.Ligne($"#{p.Id} {p.Nom} - {p.Localisation}");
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
                foreach (var p in _parcelles.Filtrer(statutFiltre)) _view.Ligne($"#{p.Id} {p.Nom} - {p.SuperficieHa} ha");
                break;
        }
    });

    private void Cultures() => Gerer(() =>
    {
        _view.Titre("Cultures");
        _view.Ligne("1. Ajouter  2. Lister  3. Prêtes à récolter  4. Rechercher  5. Modifier  6. Supprimer");
        switch (_view.LireEntier("Choix : "))
        {
            case 1:
                _cultures.Ajouter(new Culture
                {
                    ParcelleId = _view.LireEntier("Id parcelle : "), Nom = _view.LireTexte("Nom : "),
                    SuperficieOccupeeHa = _view.LireDouble("Surface occupée ha : "),
                    DateSemis = _view.LireDate("Date de semis : "), CycleJours = _view.LireEntier("Cycle en jours : ")
                });
                break;
            case 2:
                foreach (var c in _cultures.ObtenirToutes()) _view.Ligne($"#{c.Id} {c.Nom} - {c.Statut} - récolte prévue {c.DateRecoltePrevue:d}");
                break;
            case 3:
                foreach (var c in _cultures.PretesARecolter()) _view.Ligne($"#{c.Id} {c.Nom} - prévue {c.DateRecoltePrevue:d}");
                break;
            case 4:
                foreach (var c in _cultures.Rechercher(_view.LireTexte("Nom ou partie du nom : "))) _view.Ligne($"#{c.Id} {c.Nom} - parcelle {c.ParcelleId}");
                break;
            case 5:
                var idModifier = _view.LireEntier("Id culture : ");
                var culture = _cultures.Obtenir(idModifier);
                culture.Nom = _view.LireTexte($"Nom ({culture.Nom}) : ");
                culture.SuperficieOccupeeHa = _view.LireDouble($"Surface ({culture.SuperficieOccupeeHa}) : ");
                culture.CycleJours = _view.LireEntier($"Cycle ({culture.CycleJours}) : ");
                _cultures.Modifier(culture);
                break;
            case 6:
                _cultures.Supprimer(_view.LireEntier("Id culture : "));
                _view.Ligne("Culture supprimée.");
                break;
        }
    });

    private void Depenses() => Gerer(() =>
    {
        _view.Titre("Dépenses");
        _view.Ligne("1. Ajouter  2. Lister  3. Total culture  4. Rechercher  5. Totaux par catégorie  6. Supprimer");
        switch (_view.LireEntier("Choix : "))
        {
            case 1:
                var saisieCategorie = _view.LireTexte("Catégorie (Semence, Engrais, etc.) : ");
                var categorie = Enum.TryParse<CategorieDepense>(saisieCategorie, true, out var parsed) ? parsed : CategorieDepense.Autre;
                _depenses.Ajouter(new Depense
                {
                    CultureId = _view.LireEntier("Id culture : "), Categorie = categorie,
                    Description = _view.LireTexte("Description : "), Montant = _view.LireDecimal("Montant : "), Date = DateTime.Now
                });
                break;
            case 2:
                foreach (var d in _depenses.ObtenirToutes()) _view.Ligne($"#{d.Id} Culture {d.CultureId} - {d.Categorie} - {d.Montant:C}");
                break;
            case 3:
                var id = _view.LireEntier("Id culture : ");
                _view.Ligne($"Total : {_depenses.TotalCulture(id):C}");
                break;
            case 4:
                var cultureId = _view.LireEntier("Id culture (0 pour toutes) : ");
                foreach (var d in _depenses.Rechercher(cultureId == 0 ? null : cultureId)) _view.Ligne($"#{d.Id} Culture {d.CultureId} - {d.Categorie} - {d.Montant:C}");
                break;
            case 5:
                foreach (var total in _depenses.TotauxParCategorie()) _view.Ligne($"{total.Key} : {total.Value:C}");
                break;
            case 6:
                _depenses.Supprimer(_view.LireEntier("Id dépense : "));
                break;
        }
    });

    private void Recoltes() => Gerer(() =>
    {
        _view.Titre("Récoltes");
        _view.Ligne("1. Ajouter  2. Lister  3. Rechercher  4. Supprimer");
        switch (_view.LireEntier("Choix : "))
        {
            case 1:
                _recoltes.Ajouter(new Recolte
                {
                    CultureId = _view.LireEntier("Id culture : "), Date = _view.LireDate("Date récolte : "),
                    QuantiteKg = _view.LireDouble("Quantité kg : ")
                });
                break;
            case 2:
                foreach (var r in _recoltes.ObtenirToutes()) _view.Ligne($"#{r.Id} Culture {r.CultureId} - {r.QuantiteKg} kg - {r.Date:d}");
                break;
            case 3:
                var cultureId = _view.LireEntier("Id culture (0 pour toutes) : ");
                foreach (var r in _recoltes.Rechercher(cultureId == 0 ? null : cultureId)) _view.Ligne($"#{r.Id} Culture {r.CultureId} - {r.QuantiteKg} kg - {r.Date:d}");
                break;
            case 4:
                _recoltes.Supprimer(_view.LireEntier("Id récolte : "));
                break;
        }
    });

    private void Rendements() => Gerer(() =>
    {
        _view.Titre("Rendements");
        _view.Ligne("1. Culture  2. Parcelle  3. Types  4. Classement cultures");
        switch (_view.LireEntier("Choix : "))
        {
            case 1:
                var cid = _view.LireEntier("Id culture : ");
                _view.Ligne($"Rendement : {_rendements.RendementCulture(cid):0.##} kg/ha");
                break;
            case 2:
                var pid = _view.LireEntier("Id parcelle : ");
                _view.Ligne($"Rendement : {_rendements.RendementParcelle(pid):0.##} kg/ha");
                break;
            case 3:
                foreach (var item in _rendements.RendementMoyenParType()) _view.Ligne($"{item.Key} : {item.Value:0.##} kg/ha");
                break;
            case 4:
                foreach (var item in _rendements.ClassementCultures()) _view.Ligne($"{item.Culture.Nom} : {item.Rendement:0.##} kg/ha");
                break;
        }
    });
}

// Marqueur utilisé uniquement pour organiser les exceptions métier locales.
public interface PlantaGestExceptionMarker { }
