using PlantaGest.Models;

namespace PlantaGest.Repositories;

public class RecolteRepository : RepositoryBase<Recolte>, IRecolteRepository
{
    public List<Recolte> ListerParCulture(int cultureId) =>
        Filtrer(r => r.CultureId == cultureId);

    public List<Recolte> ListerParPeriode(DateTime debut, DateTime fin) =>
        Filtrer(r => r.Date >= debut && r.Date <= fin);
}
