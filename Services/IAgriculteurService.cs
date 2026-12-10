using PlantaGest.Models;

namespace PlantaGest.Services;

public interface IAgriculteurService
{
    /// <summary>Crée le profil (RG8 : un seul profil possible).</summary>
    Agriculteur Creer(Agriculteur agriculteur);

    /// <summary>Retourne le profil, ou null s'il n'a pas encore été créé.</summary>
    Agriculteur? ObtenirProfil();

    Agriculteur Modifier(Agriculteur modifications);
}
