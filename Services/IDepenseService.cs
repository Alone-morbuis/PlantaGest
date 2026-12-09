using PlantaGest.Models;

namespace PlantaGest.Services;

/// <summary>
/// Contrat des opérations métier liées aux dépenses.
/// </summary>
public interface IDepenseService
{
    Depense Ajouter(Depense depense);
    IReadOnlyList<Depense> ObtenirToutes();
    IReadOnlyList<Depense> Rechercher(int? cultureId = null, CategorieDepense? categorie = null, DateTime? debut = null, DateTime? fin = null);
    void Supprimer(int id);
    decimal TotalCulture(int cultureId);
    decimal TotalCategorie(CategorieDepense categorie);
    IReadOnlyDictionary<CategorieDepense, decimal> TotauxParCategorie();
}
