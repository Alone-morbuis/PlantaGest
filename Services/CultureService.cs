using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Repositories;

namespace PlantaGest.Services;

public class CultureService : ICultureService
{
    private readonly ICultureRepository _repo;
    private readonly IParcelleRepository _parcelleRepo;
    private readonly IDepenseRepository _depenseRepo;
    private readonly IRecolteRepository _recolteRepo;

    public CultureService(
        ICultureRepository repo,
        IParcelleRepository parcelleRepo,
        IDepenseRepository depenseRepo,
        IRecolteRepository recolteRepo)
    {
        _repo = repo;
        _parcelleRepo = parcelleRepo;
        _depenseRepo = depenseRepo;
        _recolteRepo = recolteRepo;
    }

    public Culture Ajouter(Culture culture)
    {
        culture.Statut = StatutCulture.EnCours;
        Valider(culture);
        _repo.Ajouter(culture);
        return culture;
    }

    public Culture Modifier(Culture culture)
    {
        ObtenirParId(culture.Id);
        Valider(culture);
        _repo.Modifier(culture);
        return culture;
    }

    public void Supprimer(int id)
    {
        ObtenirParId(id);

        // RG6 : une culture ayant des dépenses ou des récoltes ne peut pas être supprimée
        if (_depenseRepo.ListerParCulture(id).Any() || _recolteRepo.ListerParCulture(id).Any())
            throw new SuppressionImpossibleException(
                "Cette culture a des dépenses ou des récoltes : passez-la plutôt au statut Abandonnée.");

        _repo.Supprimer(id);
    }

    public Culture ObtenirParId(int id) =>
        _repo.TrouverParId(id) ?? throw new EntiteIntrouvableException("Culture", id);

    public List<Culture> Lister() => _repo.ListerTous();

    public List<Culture> RechercherParNom(string mot) => _repo.RechercherParNom(mot);

    public List<Culture> ListerParParcelle(int parcelleId) => _repo.ListerParParcelle(parcelleId);

    public List<Culture> ListerPretes(int jours = 7) =>
        _repo.ListerTous()
             .Where(c => c.EstPrete(jours))
             .OrderBy(c => c.DateRecoltePrevue())
             .ToList();

    // ---- méthodes privées ----

    private void Valider(Culture c)
    {
        if (string.IsNullOrWhiteSpace(c.Nom))
            throw new PlantaGestException("Le nom de la culture est obligatoire.");

        if (c.SuperficieOccupeeHa <= 0)
            throw new SuperficieInvalideException();

        if (c.CycleJours <= 0)
            throw new PlantaGestException("La durée du cycle (en jours) doit être strictement positive.");

        var parcelle = _parcelleRepo.TrouverParId(c.ParcelleId)
            ?? throw new EntiteIntrouvableException("Parcelle", c.ParcelleId);

        // RG2 : la surface des cultures en cours ne dépasse pas celle de la parcelle
        if (c.Statut == StatutCulture.EnCours)
        {
            double occupee = _repo.ListerParParcelle(parcelle.Id)
                                  .Where(x => x.Statut == StatutCulture.EnCours && x.Id != c.Id)
                                  .Sum(x => x.SuperficieOccupeeHa);

            if (occupee + c.SuperficieOccupeeHa > parcelle.SuperficieHa)
                throw new SuperficieInvalideException(
                    $"Surface insuffisante : il reste {Math.Round(parcelle.SuperficieHa - occupee, 2)} ha sur la parcelle « {parcelle.Nom} ».");
        }
    }
}
