using PlantaGest.Models;

namespace PlantaGest.Repositories;

public interface IRecolteRepository : IRepository<Recolte>
{
    List<Recolte> ListerParCulture(int cultureId);
    List<Recolte> ListerParPeriode(DateTime debut, DateTime fin);
}
