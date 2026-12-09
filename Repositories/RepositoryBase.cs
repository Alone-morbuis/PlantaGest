using PlantaGest.Models;

namespace PlantaGest.Repositories;

/// <summary>
/// Stockage générique en mémoire (List&lt;T&gt;, sans base de données).
/// Le verrou protège la liste car la console et l'API REST l'utilisent en même temps.
/// </summary>
public abstract class RepositoryBase<T> : IRepository<T> where T : class, IEntite
{
    private readonly List<T> _donnees = new();
    private readonly object _verrou = new();
    private int _prochainId = 1;

    public void Ajouter(T entite)
    {
        lock (_verrou)
        {
            entite.Id = _prochainId++;
            _donnees.Add(entite);
        }
    }

    public bool Modifier(T entite)
    {
        lock (_verrou)
        {
            int index = _donnees.FindIndex(e => e.Id == entite.Id);
            if (index < 0) return false;
            _donnees[index] = entite;
            return true;
        }
    }

    public bool Supprimer(int id)
    {
        lock (_verrou)
        {
            return _donnees.RemoveAll(e => e.Id == id) > 0;
        }
    }

    public T? TrouverParId(int id)
    {
        lock (_verrou)
        {
            return _donnees.FirstOrDefault(e => e.Id == id);
        }
    }

    public List<T> ListerTous()
    {
        lock (_verrou)
        {
            return _donnees.ToList();
        }
    }

    /// <summary>Retourne les éléments qui respectent la condition (expression lambda).</summary>
    protected List<T> Filtrer(Func<T, bool> condition)
    {
        lock (_verrou)
        {
            return _donnees.Where(condition).ToList();
        }
    }
}
