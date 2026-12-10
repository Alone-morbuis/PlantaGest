using PlantaGest.Models;

namespace PlantaGest.Services;

/// <summary>
/// Contrat des opérations métier liées aux parcelles.
/// </summary>
public interface IParcelleService
{
    Parcelle Ajouter(Parcelle parcelle);
    IReadOnlyList<Parcelle> ObtenirToutes();
    IReadOnlyList<Parcelle> Rechercher(string texte);
    IReadOnlyList<Parcelle> Filtrer(StatutParcelle statut);
    Parcelle Modifier(Parcelle parcelle);
    void Supprimer(int id);
    double SurfaceDisponible(int id);
}
