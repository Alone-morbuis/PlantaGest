using PlantaGest.Models;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

/// <summary>
/// Gère les interactions console pour les dépenses.
/// </summary>
public sealed class DepenseController
{
    private readonly ConsoleView _view;
    private readonly IDepenseService _depenses;
    private readonly ICultureService _cultures;

    public DepenseController(ConsoleView view, IDepenseService depenses, ICultureService cultures)
    {
        _view = view;
        _depenses = depenses;
        _cultures = cultures;
    }

    public void Executer()
    {
        _view.Titre("Dépenses");
        _view.Ligne("1. Ajouter  2. Lister  3. Total culture  4. Rechercher  5. Totaux par catégorie  6. Supprimer");

        var nomsCultures = _cultures.ObtenirToutes().ToDictionary(c => c.Id, c => c.Nom);

        switch (_view.LireEntier("Choix : "))
        {
            case 1:
                foreach (var c in _cultures.ObtenirToutes())
                    _view.Ligne($"  #{c.Id} {c.Nom}");

                var saisieCategorie = _view.LireTexte("Catégorie (Semence, Engrais, etc.) : ");
                var categorie = Enum.TryParse<CategorieDepense>(saisieCategorie, true, out var parsed)
                    ? parsed
                    : CategorieDepense.Autre;

                _depenses.Ajouter(new Depense
                {
                    CultureId = _view.LireEntier("Id culture : "),
                    Categorie = categorie,
                    Description = _view.LireTexte("Description : "),
                    Montant = _view.LireDecimal("Montant : "),
                    Date = DateTime.Now
                });
                break;

            case 2:
                foreach (var d in _depenses.ObtenirToutes())
                {
                    var nomC = nomsCultures.GetValueOrDefault(d.CultureId, $"Culture #{d.CultureId}");
                    _view.Ligne($"#{d.Id} {nomC} - {d.Categorie} - {d.Montant:C}");
                }
                break;

            case 3:
                var id = _view.LireEntier("Id culture : ");
                _view.Ligne($"Total : {_depenses.TotalCulture(id):C}");
                break;

            case 4:
                var cultureId = _view.LireEntier("Id culture (0 pour toutes) : ");
                foreach (var d in _depenses.Rechercher(cultureId == 0 ? null : cultureId))
                {
                    var nomC = nomsCultures.GetValueOrDefault(d.CultureId, $"Culture #{d.CultureId}");
                    _view.Ligne($"#{d.Id} {nomC} - {d.Categorie} - {d.Montant:C}");
                }
                break;

            case 5:
                foreach (var total in _depenses.TotauxParCategorie())
                    _view.Ligne($"{total.Key} : {total.Value:C}");
                break;

            case 6:
                _depenses.Supprimer(_view.LireEntier("Id dépense : "));
                break;
        }
    }
}
