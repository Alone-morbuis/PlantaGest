using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Repositories;

namespace PlantaGest.Services;

/// <summary>
/// Calcule les rendements (kg/ha) par culture, parcelle, type et année.
/// </summary>
public sealed class RendementService : IRendementService
{
    private readonly IRepository<Culture> _cultures;
    private readonly IRepository<Parcelle> _parcelles;
    private readonly IRepository<Recolte> _recoltes;

    public RendementService(IRepository<Culture> cultures, IRepository<Parcelle> parcelles, IRepository<Recolte> recoltes)
    {
        _cultures = cultures;
        _parcelles = parcelles;
        _recoltes = recoltes;
    }

    public double RendementCulture(int cultureId)
    {
        var culture = _cultures.GetById(cultureId) ?? throw new CasEntiteIntrouvableException("Culture introuvable.");
        var total = _recoltes.GetAll().Where(r => r.CultureId == cultureId).Sum(r => r.QuantiteKg);
        return culture.SuperficieOccupeeHa <= 0 ? 0 : total / culture.SuperficieOccupeeHa;
    }

    public double RendementParcelle(int parcelleId)
    {
        if (_parcelles.GetById(parcelleId) is null) throw new CasEntiteIntrouvableException("Parcelle introuvable.");
        var cultures = _cultures.GetAll().Where(c => c.ParcelleId == parcelleId).ToList();
        var superficie = cultures.Sum(c => c.SuperficieOccupeeHa);
        var ids = cultures.Select(c => c.Id).ToHashSet();
        var total = _recoltes.GetAll().Where(r => ids.Contains(r.CultureId)).Sum(r => r.QuantiteKg);
        return superficie <= 0 ? 0 : total / superficie;
    }

    public IReadOnlyDictionary<string, double> RendementMoyenParType()
    {
        return _cultures.GetAll().GroupBy(c => c.Nom, StringComparer.OrdinalIgnoreCase).ToDictionary(
            g => g.Key,
            g =>
            {
                var ids = g.Select(c => c.Id).ToHashSet();
                var superficie = g.Sum(c => c.SuperficieOccupeeHa);
                var total = _recoltes.GetAll().Where(r => ids.Contains(r.CultureId)).Sum(r => r.QuantiteKg);
                return superficie <= 0 ? 0 : total / superficie;
            }, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<(Culture Culture, double Rendement)> ClassementCultures() => _cultures.GetAll()
        .Select(c => (Culture: c, Rendement: RendementCulture(c.Id)))
        .OrderByDescending(x => x.Rendement).ToList();

    public IReadOnlyList<(Parcelle Parcelle, double Rendement)> ClassementParcelles() => _parcelles.GetAll()
        .Select(p => (Parcelle: p, Rendement: RendementParcelle(p.Id)))
        .OrderByDescending(x => x.Rendement).ToList();

    public IReadOnlyDictionary<int, double> RendementParAnnee() => _recoltes.GetAll()
        .GroupBy(r => r.Date.Year)
        .ToDictionary(g => g.Key, g =>
        {
            var ids = g.Select(r => r.CultureId).Distinct().ToHashSet();
            var superficie = _cultures.GetAll().Where(c => ids.Contains(c.Id)).Sum(c => c.SuperficieOccupeeHa);
            var total = g.Sum(r => r.QuantiteKg);
            return superficie <= 0 ? 0 : total / superficie;
        });
}
