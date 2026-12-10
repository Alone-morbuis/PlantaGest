using PlantaGest.Models;

namespace PlantaGest.Services;

/// <summary>
/// Contrat des opérations métier liées au profil de l'exploitant.
/// </summary>
public interface IAgriculteurService
{
    Agriculteur Creer(Agriculteur agriculteur);
    Agriculteur Obtenir();
    Agriculteur Modifier(Agriculteur agriculteur);
}
