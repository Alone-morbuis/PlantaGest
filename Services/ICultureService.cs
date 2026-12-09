using PlantaGest.Models;

namespace PlantaGest.Services;

public interface ICultureService
{
    Culture Ajouter(Culture culture);
    Culture Modifier(Culture culture);
    void Supprimer(int id);
    Culture ObtenirParId(int id);
    List<Culture> Lister();
    List<Culture> RechercherParNom(string mot);
    List<Culture> ListerParParcelle(int parcelleId);
    List<Culture> ListerPretes(int jours = 7);
}
