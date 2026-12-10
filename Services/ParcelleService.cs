using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Repositories;

namespace PlantaGest.Services;

/// <summary>
/// Gère les règles métier et les opérations sur les parcelles.
/// </summary>
public sealed class ParcelleService : IParcelleService
{
    private readonly IRepository<Parcelle> _repository;
    private readonly IRepository<Culture> _cultures;
    private readonly IRepository<Bailleur> _bailleurs;

    public ParcelleService(IRepository<Parcelle> repository, IRepository<Culture> cultures, IRepository<Bailleur> bailleurs)
    {
        _repository = repository;
        _cultures = cultures;
        _bailleurs = bailleurs;
    }

    public Parcelle Ajouter(Parcelle parcelle)
    {
        if (parcelle.SuperficieHa <= 0)
            throw new SuperficieInvalideException("La superficie doit être strictement positive.");

        // RG1 : une parcelle louée doit avoir un bailleur et un coût positif
        if (parcelle.Statut == StatutParcelle.Louee)
        {
            if (parcelle.BailleurId is null)
                throw new BailleurRequisException("Une parcelle louée doit avoir un bailleur.");
            if (_bailleurs.GetById(parcelle.BailleurId.Value) is null)
                throw new CasEntiteIntrouvableException("Bailleur introuvable.");
            if (parcelle.CoutLocation <= 0)
                throw new MontantInvalideException("Le coût de location doit être strictement positif.");
        }
        else
        {
            parcelle.BailleurId = null;
        }

        return _repository.Add(parcelle);
    }

    public IReadOnlyList<Parcelle> ObtenirToutes() => _repository.GetAll();

    public IReadOnlyList<Parcelle> Rechercher(string texte) => _repository.GetAll()
        .Where(p => p.Nom.Contains(texte, StringComparison.OrdinalIgnoreCase)
            || p.Localisation.Contains(texte, StringComparison.OrdinalIgnoreCase))
        .ToList();

    public IReadOnlyList<Parcelle> Filtrer(StatutParcelle statut) =>
        _repository.GetAll().Where(p => p.Statut == statut).ToList();

    public Parcelle Modifier(Parcelle parcelle)
    {
        if (parcelle.SuperficieHa <= 0)
            throw new SuperficieInvalideException("La superficie doit être strictement positive.");

        if (parcelle.Statut == StatutParcelle.Louee && (parcelle.BailleurId is null || parcelle.CoutLocation <= 0))
            throw new BailleurRequisException("Une parcelle louée requiert un bailleur et un coût positif.");

        if (_cultures.GetAll().Where(c => c.ParcelleId == parcelle.Id && c.Statut == StatutCulture.EnCours).Sum(c => c.SuperficieOccupeeHa) > parcelle.SuperficieHa)
            throw new SuperficieInvalideException("Les cultures dépassent la nouvelle superficie de la parcelle.");

        if (!_repository.Update(parcelle))
            throw new CasEntiteIntrouvableException("Parcelle introuvable.");

        return parcelle;
    }

    public void Supprimer(int id)
    {
        if (_repository.GetById(id) is null)
            throw new CasEntiteIntrouvableException("Parcelle introuvable.");

        // RG7 : une parcelle ne peut être supprimée que si elle n'a aucune culture
        if (_cultures.GetAll().Any(c => c.ParcelleId == id))
            throw new SuppressionImpossibleException("La parcelle possède encore des cultures.");

        _repository.Delete(id);
    }

    public double SurfaceDisponible(int id)
    {
        var parcelle = _repository.GetById(id) ?? throw new CasEntiteIntrouvableException("Parcelle introuvable.");
        var occupee = _cultures.GetAll()
            .Where(c => c.ParcelleId == id && c.Statut == StatutCulture.EnCours)
            .Sum(c => c.SuperficieOccupeeHa);
        return Math.Max(0, parcelle.SuperficieHa - occupee);
    }
}
