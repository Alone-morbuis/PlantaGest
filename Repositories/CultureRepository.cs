using PlantaGest.Models;

namespace PlantaGest.Repositories;

public class CultureRepository : RepositoryBase<Culture>, ICultureRepository
{
    public List<Culture> RechercherParNom(string mot) =>
        Filtrer(c => c.Nom.Contains(mot, StringComparison.OrdinalIgnoreCase));

    public List<Culture> ListerParParcelle(int parcelleId) =>
        Filtrer(c => c.ParcelleId == parcelleId);
}
