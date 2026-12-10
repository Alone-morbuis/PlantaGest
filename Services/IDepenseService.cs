using PlantaGest.Models;

namespace PlantaGest.Services;

public interface IDepenseService
{
    Depense Ajouter(Depense depense);
    void Supprimer(int id);
    Depense ObtenirParId(int id);
    List<Depense> Lister();
    List<Depense> ListerParCulture(int cultureId);
    List<Depense> ListerParCategorie(CategorieDepense categorie);
    List<Depense> ListerParPeriode(DateTime debut, DateTime fin);
    decimal TotalParCulture(int cultureId);
    Dictionary<CategorieDepense, decimal> TotalParCategorie();
}
