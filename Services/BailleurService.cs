using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Repositories;

namespace PlantaGest.Services;

public class BailleurService : IBailleurService
{
    private readonly IBailleurRepository _repo;
    private readonly IParcelleRepository _parcelleRepo;

    public BailleurService(IBailleurRepository repo, IParcelleRepository parcelleRepo)
    {
        _repo = repo;
        _parcelleRepo = parcelleRepo;
    }

    public Bailleur Ajouter(Bailleur bailleur)
    {
        Valider(bailleur);
        _repo.Ajouter(bailleur);
        return bailleur;
    }

    public Bailleur Modifier(Bailleur bailleur)
    {
        Valider(bailleur);
        if (!_repo.Modifier(bailleur))
            throw new EntiteIntrouvableException("Bailleur", bailleur.Id);
        return bailleur;
    }

    public void Supprimer(int id)
    {
        ObtenirParId(id); // lève EntiteIntrouvableException si absent

        if (_parcelleRepo.ListerParBailleur(id).Any())
            throw new SuppressionImpossibleException("Ce bailleur a encore des parcelles.");

        _repo.Supprimer(id);
    }

    public Bailleur ObtenirParId(int id) =>
        _repo.TrouverParId(id) ?? throw new EntiteIntrouvableException("Bailleur", id);

    public List<Bailleur> Lister() => _repo.ListerTous();

    public List<Bailleur> RechercherParNom(string mot) => _repo.RechercherParNom(mot);

    public List<Parcelle> ParcellesDuBailleur(int bailleurId)
    {
        ObtenirParId(bailleurId);
        return _parcelleRepo.ListerParBailleur(bailleurId);
    }

    public decimal TotalLoyers(int bailleurId) =>
        ParcellesDuBailleur(bailleurId).Sum(p => p.CoutLocation);

    private static void Valider(Bailleur b)
    {
        if (string.IsNullOrWhiteSpace(b.Nom))
            throw new PlantaGestException("Le nom du bailleur est obligatoire.");
    }
}
