using PlantaGest.Models;

namespace PlantaGest.Repositories;

public class BailleurRepository : RepositoryBase<Bailleur>, IBailleurRepository
{
    public List<Bailleur> RechercherParNom(string mot) =>
        Filtrer(b => b.Nom.Contains(mot, StringComparison.OrdinalIgnoreCase));
}
