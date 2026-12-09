
using Microsoft.Extensions.DependencyInjection;
using PlantaGest.Models;
using PlantaGest.Services;

namespace PlantaGest.Data;

public static class DataSeeder
{
    public static void Initialiser(IServiceProvider services)
    {
        var agriculteurService =
            services.GetRequiredService<IAgriculteurService>();

        var bailleurService =
            services.GetRequiredService<IBailleurService>();

        var parcelleService =
            services.GetRequiredService<IParcelleService>();

        var cultureService =
            services.GetRequiredService<ICultureService>();

        // Éviter les doublons au démarrage
        if (agriculteurService.ObtenirProfil() is not null)
            return;

        // 1. Exploitant
        agriculteurService.Creer(new Agriculteur
        {
            Nom = "MBOG",
            Prenom = "Jean-Paul",
            Telephone = "690123456",
            Localite = "Douala, Yassa"
        });

        // 2. Bailleurs
        var bailleur1 = bailleurService.Ajouter(new Bailleur
        {
            Nom = "NGONO Marie",
            Telephone = "677111222"
        });

        var bailleur2 = bailleurService.Ajouter(new Bailleur
        {
            Nom = "FOTSO Alain",
            Telephone = "699333444"
        });

        bailleurService.Ajouter(new Bailleur
        {
            Nom = "TCHOUPO Bernard",
            Telephone = "655555666"
        });

        // 3. Parcelles
        var parcellePropre = parcelleService.Ajouter(new Parcelle
        {
            Nom = "Champ familial",
            SuperficieHa = 5.0,
            Localisation = "Yassa, Douala",
            Statut = StatutParcelle.Propre
        });

        var parcelleLouee1 = parcelleService.Ajouter(new Parcelle
        {
            Nom = "Parcelle du ruisseau",
            SuperficieHa = 3.5,
            Localisation = "Dibamba, Douala",
            Statut = StatutParcelle.Louee,
            BailleurId = bailleur1.Id,
            CoutLocation = 150000
        });

        var parcelleLouee2 = parcelleService.Ajouter(new Parcelle
        {
            Nom = "Terrain de la colline",
            SuperficieHa = 2.0,
            Localisation = "Loum, Littoral",
            Statut = StatutParcelle.Louee,
            BailleurId = bailleur2.Id,
            CoutLocation = 100000
        });

        // 4. Cultures
        cultureService.Ajouter(new Culture
        {
            ParcelleId = parcellePropre.Id,
            Nom = "Maïs",
            SuperficieOccupeeHa = 2.0,
            DateSemis = DateTime.Today.AddDays(-27),
            CycleJours = 30
        });

        cultureService.Ajouter(new Culture
        {
            ParcelleId = parcellePropre.Id,
            Nom = "Manioc",
            SuperficieOccupeeHa = 1.5,
            DateSemis = DateTime.Today.AddDays(-45),
            CycleJours = 180
        });

        cultureService.Ajouter(new Culture
        {
            ParcelleId = parcelleLouee1.Id,
            Nom = "Tomate",
            SuperficieOccupeeHa = 1.5,
            DateSemis = DateTime.Today.AddDays(-50),
            CycleJours = 90
        });

        cultureService.Ajouter(new Culture
        {
            ParcelleId = parcelleLouee2.Id,
            Nom = "Piment",
            SuperficieOccupeeHa = 1.0,
            DateSemis = DateTime.Today.AddDays(-20),
            CycleJours = 120
        });
    }
}
