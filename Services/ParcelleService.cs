using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Repositories;

namespace PlantaGest.Services;

public class ParcelleService : IParcelleService
{
    private readonly IParcelleRepository _repo;
    private readonly IBailleurRepository _bailleurRepo;
    private readonly ICultureRepository _cultureRepo;
    private readonly IAgriculteurRepository _agriculteurRepo;

    public ParcelleService(
        IParcelleRepository repo,
        IBailleurRepository bailleurRepo,
        ICultureRepository cultureRepo,
        IAgriculteurRepository agriculteurRepo)
    {
        _repo = repo;
        _bailleurRepo = bailleurRepo;
        _cultureRepo = cultureRepo;
        _agriculteurRepo = agriculteurRepo;
    }

    public Parcelle Ajouter(Parcelle parcelle)
    {
        var profil = _agriculteurRepo.ListerTous().FirstOrDefault()
            ?? throw new PlantaGestException("Créez d'abord le profil de l'exploitant.");

        parcelle.AgriculteurId = profil.Id;
        Valider(parcelle);
        _repo.Ajouter(parcelle);
        return parcelle;
    }

    public Parcelle Modifier(Parcelle parcelle)
    {
        var existante = ObtenirParId(parcelle.Id);
        parcelle.AgriculteurId = existante.AgriculteurId;
        Valider(parcelle);

        // RG2 : la nouvelle superficie doit couvrir les cultures en cours
        double occupee = SurfaceOccupee(parcelle.Id);
        if (parcelle.SuperficieHa < occupee)
            throw new SuperficieInvalideException(
                $"La superficie ne peut pas être inférieure à la surface déjà occupée ({occupee} ha).");

        _repo.Modifier(parcelle);
        return parcelle;
    }

    public void Supprimer(int id)
    {
        ObtenirParId(id);

        // RG7
        if (_cultureRepo.ListerParParcelle(id).Any())
            throw new SuppressionImpossibleException("Cette parcelle contient encore des cultures.");

        _repo.Supprimer(id);
    }

    public Parcelle ObtenirParId(int id) =>
        _repo.TrouverParId(id) ?? throw new EntiteIntrouvableException("Parcelle", id);

    public List<Parcelle> Lister() => _repo.ListerTous();

    public List<Parcelle> Rechercher(string mot) => _repo.RechercherParNomOuLocalisation(mot);

    public List<Parcelle> ListerParStatut(StatutParcelle statut) => _repo.ListerParStatut(statut);

    public double SurfaceDisponible(int parcelleId)
    {
        var parcelle = ObtenirParId(parcelleId);
        return Math.Round(parcelle.SuperficieHa - SurfaceOccupee(parcelleId), 2);
    }

    // ---- méthodes privées ----

    private double SurfaceOccupee(int parcelleId) =>
        _cultureRepo.ListerParParcelle(parcelleId)
                    .Where(c => c.Statut == StatutCulture.EnCours)
                    .Sum(c => c.SuperficieOccupeeHa);

    private void Valider(Parcelle p)
    {
        if (string.IsNullOrWhiteSpace(p.Nom))
            throw new PlantaGestException("Le nom de la parcelle est obligatoire.");

        if (p.SuperficieHa <= 0)
            throw new SuperficieInvalideException();

        if (p.Statut == StatutParcelle.Louee)
        {
            // RG1
            if (p.BailleurId is null)
                throw new BailleurRequisException();

            if (_bailleurRepo.TrouverParId(p.BailleurId.Value) is null)
                throw new EntiteIntrouvableException("Bailleur", p.BailleurId.Value);

            if (p.CoutLocation <= 0)
                throw new MontantInvalideException("Le coût de location doit être strictement positif.");
        }
        else
        {
            p.BailleurId = null;
            p.CoutLocation = 0;
        }
    }
}
