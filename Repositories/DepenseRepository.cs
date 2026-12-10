using PlantaGest.Models;

namespace PlantaGest.Repositories;

public class DepenseRepository : RepositoryBase<Depense>, IDepenseRepository
{
    public List<Depense> ListerParCulture(int cultureId) =>
        Filtrer(d => d.CultureId == cultureId);

    public List<Depense> ListerParCategorie(CategorieDepense categorie) =>
        Filtrer(d => d.Categorie == categorie);

    public List<Depense> ListerParPeriode(DateTime debut, DateTime fin) =>
        Filtrer(d => d.Date >= debut && d.Date <= fin);
}
