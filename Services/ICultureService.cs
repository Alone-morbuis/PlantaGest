using PlantaGest.Models;

namespace PlantaGest.Services;

/// <summary>
/// Contrat des opérations métier liées aux cultures.
/// </summary>
public interface ICultureService
{
    Culture Ajouter(Culture culture);
    Culture Obtenir(int id);
    IReadOnlyList<Culture> ObtenirToutes();
    IReadOnlyList<Culture> Rechercher(string texte, int? parcelleId = null);
    Culture Modifier(Culture culture);
    void Supprimer(int id);
    IReadOnlyList<Culture> PretesARecolter();
}
