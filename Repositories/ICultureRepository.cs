using PlantaGest.Models;

namespace PlantaGest.Repositories;

public interface ICultureRepository : IRepository<Culture>
{
    List<Culture> RechercherParNom(string mot);
    List<Culture> ListerParParcelle(int parcelleId);
}
