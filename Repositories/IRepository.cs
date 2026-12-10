using PlantaGest.Models;

namespace PlantaGest.Repositories;

public interface IRepository<T> where T : class, IEntite
{
    /// <summary>Ajoute l'entité et lui attribue un nouvel Id.</summary>
    void Ajouter(T entite);

    /// <summary>Remplace l'entité de même Id. Retourne false si elle n'existe pas.</summary>
    bool Modifier(T entite);

    /// <summary>Supprime l'entité. Retourne false si elle n'existe pas.</summary>
    bool Supprimer(int id);

    /// <summary>Retourne l'entité, ou null si elle n'existe pas.</summary>
    T? TrouverParId(int id);

    List<T> ListerTous();
}
