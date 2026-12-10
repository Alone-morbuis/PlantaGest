using PlantaGest.Models;

namespace PlantaGest.Services;

public interface IParcelleService
{
    Parcelle Ajouter(Parcelle parcelle);
    Parcelle Modifier(Parcelle parcelle);
    void Supprimer(int id);
    Parcelle ObtenirParId(int id);
    List<Parcelle> Lister();
    List<Parcelle> Rechercher(string mot);
    List<Parcelle> ListerParStatut(StatutParcelle statut);

    /// <summary>Superficie de la parcelle moins la surface occupée par les cultures en cours.</summary>
    double SurfaceDisponible(int parcelleId);
}
