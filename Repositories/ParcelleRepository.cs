using PlantaGest.Models;

namespace PlantaGest.Repositories;

public class ParcelleRepository : RepositoryBase<Parcelle>, IParcelleRepository
{
    public List<Parcelle> RechercherParNomOuLocalisation(string mot) =>
        Filtrer(p => p.Nom.Contains(mot, StringComparison.OrdinalIgnoreCase)
                  || p.Localisation.Contains(mot, StringComparison.OrdinalIgnoreCase));

    public List<Parcelle> ListerParStatut(StatutParcelle statut) =>
        Filtrer(p => p.Statut == statut);

    public List<Parcelle> ListerParBailleur(int bailleurId) =>
        Filtrer(p => p.BailleurId == bailleurId);
}
