using PlantaGest.Models;

namespace PlantaGest.Repositories;

public interface IDepenseRepository : IRepository<Depense>
{
    List<Depense> ListerParCulture(int cultureId);
    List<Depense> ListerParCategorie(CategorieDepense categorie);
    List<Depense> ListerParPeriode(DateTime debut, DateTime fin);
}
