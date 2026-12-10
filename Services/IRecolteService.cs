using PlantaGest.Models;

namespace PlantaGest.Services;

public interface IRecolteService
{
    Recolte Ajouter(Recolte recolte);
    void Supprimer(int id);
    Recolte ObtenirParId(int id);
    List<Recolte> Lister();
    List<Recolte> ListerParCulture(int cultureId);
    List<Recolte> ListerParPeriode(DateTime debut, DateTime fin);
}
