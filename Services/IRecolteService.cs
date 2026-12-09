using PlantaGest.Models;

namespace PlantaGest.Services;

/// <summary>
/// Contrat des opérations métier liées aux récoltes.
/// </summary>
public interface IRecolteService
{
    Recolte Ajouter(Recolte recolte);
    IReadOnlyList<Recolte> ObtenirToutes();
    IReadOnlyList<Recolte> Rechercher(int? cultureId = null, DateTime? debut = null, DateTime? fin = null);
    void Supprimer(int id);
}
