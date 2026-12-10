using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Repositories;

namespace PlantaGest.Services;

public class RecolteService : IRecolteService
{
    private readonly IRecolteRepository _repo;
    private readonly ICultureRepository _cultureRepo;

    public RecolteService(IRecolteRepository repo, ICultureRepository cultureRepo)
    {
        _repo = repo;
        _cultureRepo = cultureRepo;
    }

    public Recolte Ajouter(Recolte recolte)
    {
        var culture = _cultureRepo.TrouverParId(recolte.CultureId)
            ?? throw new EntiteIntrouvableException("Culture", recolte.CultureId);

        if (recolte.QuantiteKg <= 0)
            throw new QuantiteInvalideException();

        // RG5 : pas de récolte avant le semis
        if (recolte.Date.Date < culture.DateSemis.Date)
            throw new DateInvalideException(
                $"La date de récolte ne peut pas précéder la date de semis ({culture.DateSemis:dd/MM/yyyy}).");

        _repo.Ajouter(recolte);
        return recolte;
    }

    public void Supprimer(int id)
    {
        ObtenirParId(id);
        _repo.Supprimer(id);
    }

    public Recolte ObtenirParId(int id) =>
        _repo.TrouverParId(id) ?? throw new EntiteIntrouvableException("Récolte", id);

    public List<Recolte> Lister() => _repo.ListerTous();

    public List<Recolte> ListerParCulture(int cultureId) => _repo.ListerParCulture(cultureId);

    public List<Recolte> ListerParPeriode(DateTime debut, DateTime fin) =>
        _repo.ListerParPeriode(debut, fin);
}
