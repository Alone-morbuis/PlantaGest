using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Repositories;

namespace PlantaGest.Services;

/// <summary>
/// Gère les règles métier et les opérations sur les cultures.
/// </summary>
public sealed class CultureService : ICultureService
{
    private readonly IRepository<Culture> _repository;
    private readonly IRepository<Parcelle> _parcelles;
    private readonly IRepository<Depense> _depenses;
    private readonly IRepository<Recolte> _recoltes;

    public CultureService(
        IRepository<Culture> repository,
        IRepository<Parcelle> parcelles,
        IRepository<Depense> depenses,
        IRepository<Recolte> recoltes)
    {
        _repository = repository;
        _parcelles = parcelles;
        _depenses = depenses;
        _recoltes = recoltes;
    }

    public Culture Obtenir(int id) => _repository.GetById(id)
        ?? throw new CasEntiteIntrouvableException("Culture introuvable.");

    public Culture Ajouter(Culture culture)
    {
        var parcelle = _parcelles.GetById(culture.ParcelleId)
            ?? throw new CasEntiteIntrouvableException("Parcelle introuvable.");

        if (culture.SuperficieOccupeeHa <= 0)
            throw new SuperficieInvalideException("La superficie occupée doit être positive.");

        if (culture.CycleJours <= 0)
            throw new DateInvalideException("Le cycle doit contenir au moins un jour.");

        // RG2 : la somme des surfaces occupées en cours ne doit pas dépasser la parcelle
        var occupee = _repository.GetAll()
            .Where(c => c.ParcelleId == culture.ParcelleId && c.Statut == StatutCulture.EnCours)
            .Sum(c => c.SuperficieOccupeeHa);

        if (occupee + culture.SuperficieOccupeeHa > parcelle.SuperficieHa)
            throw new SuperficieInvalideException("La somme des surfaces dépasse la superficie de la parcelle.");

        return _repository.Add(culture);
    }

    public IReadOnlyList<Culture> ObtenirToutes() => _repository.GetAll();

    public IReadOnlyList<Culture> Rechercher(string texte, int? parcelleId = null) => _repository.GetAll()
        .Where(c => c.Nom.Contains(texte, StringComparison.OrdinalIgnoreCase)
            && (!parcelleId.HasValue || c.ParcelleId == parcelleId.Value))
        .ToList();

    public Culture Modifier(Culture culture)
    {
        Obtenir(culture.Id);
        var parcelle = _parcelles.GetById(culture.ParcelleId)
            ?? throw new CasEntiteIntrouvableException("Parcelle introuvable.");

        if (culture.SuperficieOccupeeHa <= 0)
            throw new SuperficieInvalideException("La superficie occupée doit être positive.");

        if (culture.CycleJours <= 0)
            throw new DateInvalideException("Le cycle doit contenir au moins un jour.");

        // RG2 : on exclut la culture en cours de modification du calcul de surface occupée
        var occupee = _repository.GetAll()
            .Where(c => c.ParcelleId == culture.ParcelleId && c.Statut == StatutCulture.EnCours && c.Id != culture.Id)
            .Sum(c => c.SuperficieOccupeeHa);

        if (occupee + culture.SuperficieOccupeeHa > parcelle.SuperficieHa)
            throw new SuperficieInvalideException("La modification dépasse la superficie de la parcelle.");

        if (!_repository.Update(culture))
            throw new CasEntiteIntrouvableException("Culture introuvable.");

        return culture;
    }

    public void Supprimer(int id)
    {
        var culture = _repository.GetById(id)
            ?? throw new CasEntiteIntrouvableException("Culture introuvable.");

        // RG6 : si la culture a des dépenses ou récoltes, on la passe en Abandonnée au lieu de la supprimer
        if (_depenses.GetAll().Any(d => d.CultureId == id) || _recoltes.GetAll().Any(r => r.CultureId == id))
        {
            culture.Statut = StatutCulture.Abandonnee;
            _repository.Update(culture);
            throw new SuppressionImpossibleException("La culture possède des dépenses ou récoltes ; elle a été passée au statut Abandonnée.");
        }

        _repository.Delete(id);
    }

    public IReadOnlyList<Culture> PretesARecolter()
    {
        var limite = DateTime.Now.AddDays(7);
        return _repository.GetAll()
            .Where(c => c.Statut == StatutCulture.EnCours && c.DateRecoltePrevue <= limite)
            .ToList();
    }
}
