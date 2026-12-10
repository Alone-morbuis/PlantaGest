using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Repositories;

namespace PlantaGest.Services;

public class DepenseService : IDepenseService
{
    private readonly IDepenseRepository _repo;
    private readonly ICultureRepository _cultureRepo;

    public DepenseService(IDepenseRepository repo, ICultureRepository cultureRepo)
    {
        _repo = repo;
        _cultureRepo = cultureRepo;
    }

    public Depense Ajouter(Depense depense)
    {
        if (_cultureRepo.TrouverParId(depense.CultureId) is null)
            throw new EntiteIntrouvableException("Culture", depense.CultureId);

        if (depense.Montant <= 0)
            throw new MontantInvalideException();

        _repo.Ajouter(depense);
        return depense;
    }

    public void Supprimer(int id)
    {
        ObtenirParId(id);
        _repo.Supprimer(id);
    }

    public Depense ObtenirParId(int id) =>
        _repo.TrouverParId(id) ?? throw new EntiteIntrouvableException("Dépense", id);

    public List<Depense> Lister() => _repo.ListerTous();

    public List<Depense> ListerParCulture(int cultureId) => _repo.ListerParCulture(cultureId);

    public List<Depense> ListerParCategorie(CategorieDepense categorie) =>
        _repo.ListerParCategorie(categorie);

    public List<Depense> ListerParPeriode(DateTime debut, DateTime fin) =>
        _repo.ListerParPeriode(debut, fin);

    public decimal TotalParCulture(int cultureId) =>
        _repo.ListerParCulture(cultureId).Sum(d => d.Montant);

    public Dictionary<CategorieDepense, decimal> TotalParCategorie() =>
        _repo.ListerTous()
             .GroupBy(d => d.Categorie)
             .ToDictionary(g => g.Key, g => g.Sum(d => d.Montant));
}
