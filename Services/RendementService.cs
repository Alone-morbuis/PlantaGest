using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Repositories;

namespace PlantaGest.Services;

public class RendementService : IRendementService
{
    private readonly ICultureRepository _cultureRepo;
    private readonly IParcelleRepository _parcelleRepo;
    private readonly IRecolteRepository _recolteRepo;

    public RendementService(ICultureRepository cultureRepo, IParcelleRepository parcelleRepo, IRecolteRepository recolteRepo)
    {
        _cultureRepo = cultureRepo;
        _parcelleRepo = parcelleRepo;
        _recolteRepo = recolteRepo;
    }

    public Rendement CalculerPourCulture(int cultureId)
    {
        var culture = _cultureRepo.TrouverParId(cultureId)
            ?? throw new EntiteIntrouvableException("Culture", cultureId);
        return RendementDeCulture(culture);
    }

    public Rendement CalculerPourParcelle(int parcelleId)
    {
        var parcelle = _parcelleRepo.TrouverParId(parcelleId)
            ?? throw new EntiteIntrouvableException("Parcelle", parcelleId);
        return RendementDeParcelle(parcelle);
    }

    public List<Rendement> RendementMoyenParType() =>
        _cultureRepo.ListerTous()
            .GroupBy(c => c.Nom, StringComparer.OrdinalIgnoreCase)
            .Select(g => Construire(
                PorteeRendement.TypeCulture,
                g.Key,
                g.Sum(c => TotalRecolte(c.Id)),
                g.Sum(c => c.SuperficieOccupeeHa)))
            .OrderByDescending(r => r.RendementKgHa)
            .ToList();

    public List<Rendement> ClassementCultures() =>
        _cultureRepo.ListerTous()
            .Select(RendementDeCulture)
            .OrderByDescending(r => r.RendementKgHa)
            .ToList();

    public List<Rendement> ClassementParcelles() =>
        _parcelleRepo.ListerTous()
            .Select(RendementDeParcelle)
            .OrderByDescending(r => r.RendementKgHa)
            .ToList();

    public List<Rendement> RendementParAnnee() =>
        _recolteRepo.ListerTous()
            .GroupBy(r => r.Date.Year)
            .Select(g =>
            {
                double total = g.Sum(r => r.QuantiteKg);
                double surface = g.Select(r => r.CultureId)
                                  .Distinct()
                                  .Sum(id => _cultureRepo.TrouverParId(id)?.SuperficieOccupeeHa ?? 0);
                return Construire(PorteeRendement.Annee, g.Key.ToString(), total, surface);
            })
            .OrderBy(r => r.Libelle)
            .ToList();

    // ---- méthodes privées ----

    private double TotalRecolte(int cultureId) =>
        _recolteRepo.ListerParCulture(cultureId).Sum(r => r.QuantiteKg);

    private Rendement RendementDeCulture(Culture c)
    {
        var r = Construire(PorteeRendement.Culture, c.Nom, TotalRecolte(c.Id), c.SuperficieOccupeeHa);
        r.CultureId = c.Id;
        return r;
    }

    private Rendement RendementDeParcelle(Parcelle p)
    {
        var cultures = _cultureRepo.ListerParParcelle(p.Id);
        double surface = cultures.Sum(c => c.SuperficieOccupeeHa);
        double total = cultures.Sum(c => TotalRecolte(c.Id));

        var r = Construire(PorteeRendement.Parcelle, p.Nom, total, surface);
        r.ParcelleId = p.Id;
        return r;
    }

    private static Rendement Construire(PorteeRendement portee, string libelle, double totalKg, double surfaceHa)
    {
        var r = new Rendement
        {
            Portee = portee,
            Libelle = libelle,
            TotalRecolteKg = Math.Round(totalKg, 2),
            SurfaceHa = Math.Round(surfaceHa, 2)
        };
        r.Calculer();
        return r;
    }
}
