using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Repositories;

namespace PlantaGest.Services;

/// <summary>
/// Gère les règles métier liées au profil unique de l'agriculteur.
/// </summary>
public sealed class AgriculteurService : IAgriculteurService
{
    private readonly IRepository<Agriculteur> _repository;

    public AgriculteurService(IRepository<Agriculteur> repository) => _repository = repository;

    public Agriculteur Creer(Agriculteur agriculteur)
    {
        // RG8 : un seul profil d'agriculteur existe dans le système
        if (_repository.GetAll().Count > 0)
            throw new AgriculteurDejaExistantException("Un seul profil d'agriculteur est autorisé.");

        agriculteur.DateInscription = DateTime.Now;
        return _repository.Add(agriculteur);
    }

    public Agriculteur Obtenir() => _repository.GetAll().FirstOrDefault()
        ?? throw new CasEntiteIntrouvableException("Aucun profil d'agriculteur n'a été créé.");

    public Agriculteur Modifier(Agriculteur agriculteur)
    {
        if (_repository.Update(agriculteur)) return agriculteur;
        throw new CasEntiteIntrouvableException("Profil d'agriculteur introuvable.");
    }
}
