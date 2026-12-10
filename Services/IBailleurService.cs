using PlantaGest.Models;

namespace PlantaGest.Services;

/// <summary>
/// Contrat des opérations métier liées aux bailleurs.
/// </summary>
public interface IBailleurService
{
    Bailleur Ajouter(Bailleur bailleur);
    Bailleur Obtenir(int id);
    IReadOnlyList<Bailleur> Rechercher(string nom);
    IReadOnlyList<Bailleur> ObtenirTous();
    IReadOnlyList<Parcelle> ObtenirParcelles(int id);
    decimal ObtenirTotalLoyers(int id);
    Bailleur Modifier(Bailleur bailleur);
    void Supprimer(int id);
}
