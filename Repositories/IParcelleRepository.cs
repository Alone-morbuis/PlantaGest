using PlantaGest.Models;

namespace PlantaGest.Repositories;

public interface IParcelleRepository : IRepository<Parcelle>
{
    List<Parcelle> RechercherParNomOuLocalisation(string mot);
    List<Parcelle> ListerParStatut(StatutParcelle statut);
    List<Parcelle> ListerParBailleur(int bailleurId);
}
