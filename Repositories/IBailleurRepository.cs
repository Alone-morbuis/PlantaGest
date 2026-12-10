using PlantaGest.Models;

namespace PlantaGest.Repositories;

public interface IBailleurRepository : IRepository<Bailleur>
{
    List<Bailleur> RechercherParNom(string mot);
}
