using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Repositories;

namespace PlantaGest.Services;

/// <summary>
/// Gère les règles métier et les calculs liés aux dépenses.
/// </summary>
public sealed class DepenseService : IDepenseService
{
    private readonly IRepository<Depense> _repository;
    private readonly IRepository<Culture> _cultures;

    public DepenseService(IRepository<Depense> repository, IRepository<Culture> cultures)
    {
        _repository = repository;
        _cultures = cultures;
    }

    public Depense Ajouter(Depense depense)
    {
        if (_cultures.GetById(depense.CultureId) is null)
            throw new CasEntiteIntrouvableException("Culture introuvable.");

        if (depense.Montant <= 0)
            throw new MontantInvalideException("Le montant doit être strictement positif.");

        return _repository.Add(depense);
    }

    public IReadOnlyList<Depense> ObtenirToutes() => _repository.GetAll();

    public IReadOnlyList<Depense> Rechercher(int? cultureId = null, CategorieDepense? categorie = null, DateTime? debut = null, DateTime? fin = null) =>
        _repository.GetAll().Where(d => (!cultureId.HasValue || d.CultureId == cultureId.Value)
            && (!categorie.HasValue || d.Categorie == categorie.Value)
            && (!debut.HasValue || d.Date >= debut.Value)
            && (!fin.HasValue || d.Date <= fin.Value)).ToList();

    public void Supprimer(int id)
    {
        if (!_repository.Delete(id))
            throw new CasEntiteIntrouvableException("Dépense introuvable.");
    }

    public decimal TotalCulture(int cultureId) =>
        _repository.GetAll().Where(d => d.CultureId == cultureId).Sum(d => d.Montant);

    public decimal TotalCategorie(CategorieDepense categorie) =>
        _repository.GetAll().Where(d => d.Categorie == categorie).Sum(d => d.Montant);

    public IReadOnlyDictionary<CategorieDepense, decimal> TotauxParCategorie() =>
        _repository.GetAll()
            .GroupBy(d => d.Categorie)
            .ToDictionary(g => g.Key, g => g.Sum(d => d.Montant));
}
