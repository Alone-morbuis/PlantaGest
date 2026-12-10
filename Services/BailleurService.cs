using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Repositories;

namespace PlantaGest.Services;

/// <summary>
/// Gère les règles métier et les opérations sur les bailleurs.
/// </summary>
public sealed class BailleurService : IBailleurService
{
    private readonly IRepository<Bailleur> _repository;
    private readonly IRepository<Parcelle> _parcelles;

    public BailleurService(IRepository<Bailleur> repository, IRepository<Parcelle> parcelles)
    {
        _repository = repository;
        _parcelles = parcelles;
    }

    public Bailleur Ajouter(Bailleur bailleur)
    {
        if (string.IsNullOrWhiteSpace(bailleur.Nom))
            throw new ArgumentException("Le nom du bailleur est obligatoire.");
        return _repository.Add(bailleur);
    }

    public Bailleur Obtenir(int id) => _repository.GetById(id)
        ?? throw new CasEntiteIntrouvableException("Bailleur introuvable.");

    public IReadOnlyList<Bailleur> ObtenirTous() => _repository.GetAll();

    public IReadOnlyList<Bailleur> Rechercher(string nom) =>
        _repository.GetAll().Where(b => b.Nom.Contains(nom, StringComparison.OrdinalIgnoreCase)).ToList();

    public Bailleur Modifier(Bailleur bailleur)
    {
        if (_repository.Update(bailleur)) return bailleur;
        throw new CasEntiteIntrouvableException("Bailleur introuvable.");
    }

    public IReadOnlyList<Parcelle> ObtenirParcelles(int id)
    {
        Obtenir(id);
        return _parcelles.GetAll().Where(p => p.BailleurId == id).ToList();
    }

    public decimal ObtenirTotalLoyers(int id)
    {
        Obtenir(id);
        return _parcelles.GetAll().Where(p => p.BailleurId == id).Sum(p => p.CoutLocation);
    }

    public void Supprimer(int id)
    {
        Obtenir(id);
        if (_parcelles.GetAll().Any(p => p.BailleurId == id))
            throw new SuppressionImpossibleException("Le bailleur possède des parcelles louées.");
        if (!_repository.Delete(id))
            throw new SuppressionImpossibleException("Impossible de supprimer le bailleur.");
    }
}
