using PlantaGest.Models;

namespace PlantaGest.Services;

public interface IBailleurService
{
    Bailleur Ajouter(Bailleur bailleur);
    Bailleur Modifier(Bailleur bailleur);
    void Supprimer(int id);
    Bailleur ObtenirParId(int id);
    List<Bailleur> Lister();
    List<Bailleur> RechercherParNom(string mot);
    List<Parcelle> ParcellesDuBailleur(int bailleurId);
    decimal TotalLoyers(int bailleurId);
}
