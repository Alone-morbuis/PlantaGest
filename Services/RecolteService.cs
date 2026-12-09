using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Repositories;

namespace PlantaGest.Services;

/// <summary>
/// Gère les règles métier et les opérations sur les récoltes.
/// </summary>
public sealed class RecolteService : IRecolteService
{
    private readonly IRepository<Recolte> _repository;
    private readonly IRepository<Culture> _cultures;

    public RecolteService(IRepository<Recolte> repository, IRepository<Culture> cultures)
    {
        _repository = repository;
        _cultures = cultures;
    }

    public Recolte Ajouter(Recolte recolte)
    {
        var culture = _cultures.GetById(recolte.CultureId)
            ?? throw new CasEntiteIntrouvableException("Culture introuvable.");

        if (recolte.QuantiteKg <= 0)
            throw new QuantiteInvalideException("La quantité doit être strictement positive.");

        // RG5 : la date de récolte ne peut pas précéder la date de semis
        if (recolte.Date < culture.DateSemis)
            throw new DateInvalideException("La récolte ne peut précéder la date de semis.");

        return _repository.Add(recolte);
    }

    public IReadOnlyList<Recolte> ObtenirToutes() => _repository.GetAll();

    public IReadOnlyList<Recolte> Rechercher(int? cultureId = null, DateTime? debut = null, DateTime? fin = null) =>
        _repository.GetAll().Where(r => (!cultureId.HasValue || r.CultureId == cultureId.Value)
            && (!debut.HasValue || r.Date >= debut.Value)
            && (!fin.HasValue || r.Date <= fin.Value)).ToList();

    public void Supprimer(int id)
    {
        if (!_repository.Delete(id))
            throw new CasEntiteIntrouvableException("Récolte introuvable.");
    }
}
