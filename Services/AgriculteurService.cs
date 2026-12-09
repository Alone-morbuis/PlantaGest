using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Repositories;

namespace PlantaGest.Services;

public class AgriculteurService : IAgriculteurService
{
    private readonly IAgriculteurRepository _repo;

    public AgriculteurService(IAgriculteurRepository repo) => _repo = repo;

    public Agriculteur Creer(Agriculteur agriculteur)
    {
        if (_repo.ListerTous().Any())
            throw new AgriculteurDejaExistantException();

        Valider(agriculteur);
        agriculteur.DateInscription = DateTime.Now;
        _repo.Ajouter(agriculteur);
        return agriculteur;
    }

    public Agriculteur? ObtenirProfil() => _repo.ListerTous().FirstOrDefault();

    public Agriculteur Modifier(Agriculteur modifications)
    {
        var existant = ObtenirProfil() ?? throw new EntiteIntrouvableException("Agriculteur", 0);
        Valider(modifications);

        modifications.Id = existant.Id;
        modifications.DateInscription = existant.DateInscription;
        _repo.Modifier(modifications);
        return modifications;
    }

    private static void Valider(Agriculteur a)
    {
        if (string.IsNullOrWhiteSpace(a.Nom))
            throw new PlantaGestException("Le nom est obligatoire.");
    }
}
