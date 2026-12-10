using Microsoft.Extensions.DependencyInjection;
using PlantaGest.Models;
using PlantaGest.Services;

namespace PlantaGest.Data;

public static class DataSeeder
{
    public static void Initialiser(IServiceProvider services)
    {
        var agriculteurService = services.GetRequiredService<IAgriculteurService>();
        var bailleurService = services.GetRequiredService<IBailleurService>();
        var parcelleService = services.GetRequiredService<IParcelleService>();
        var cultureService = services.GetRequiredService<ICultureService>();
        var depenseService = services.GetRequiredService<IDepenseService>();
        var recolteService = services.GetRequiredService<IRecolteService>();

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
        var mais = cultureService.Ajouter(new Culture
        {
            ParcelleId = parcellePropre.Id,
            Nom = "Maïs",
            SuperficieOccupeeHa = 2.0,
            DateSemis = DateTime.Today.AddDays(-100),
            CycleJours = 105 // presque prête
        });

        var manioc = cultureService.Ajouter(new Culture
        {
            ParcelleId = parcellePropre.Id,
            Nom = "Manioc",
            SuperficieOccupeeHa = 1.5,
            DateSemis = DateTime.Today.AddDays(-200),
            CycleJours = 300
        });

        var tomate = cultureService.Ajouter(new Culture
        {
            ParcelleId = parcelleLouee1.Id,
            Nom = "Tomate",
            SuperficieOccupeeHa = 1.5,
            DateSemis = DateTime.Today.AddDays(-90),
            CycleJours = 90
        });

        var piment = cultureService.Ajouter(new Culture
        {
            ParcelleId = parcelleLouee2.Id,
            Nom = "Piment",
            SuperficieOccupeeHa = 1.0,
            DateSemis = DateTime.Today.AddDays(-40),
            CycleJours = 120
        });

        // 5. Dépenses
        depenseService.Ajouter(new Depense
        {
            CultureId = mais.Id,
            Categorie = CategorieDepense.Semence,
            Description = "Semences de maïs",
            Montant = 25000,
            Date = DateTime.Today.AddDays(-99)
        });
        depenseService.Ajouter(new Depense
        {
            CultureId = mais.Id,
            Categorie = CategorieDepense.Sarclage,
            Description = "Premier sarclage",
            Montant = 30000,
            Date = DateTime.Today.AddDays(-70)
        });
        depenseService.Ajouter(new Depense
        {
            CultureId = mais.Id,
            Categorie = CategorieDepense.Traitement,
            Description = "Insecticide",
            Montant = 18000,
            Date = DateTime.Today.AddDays(-50)
        });
        depenseService.Ajouter(new Depense
        {
            CultureId = manioc.Id,
            Categorie = CategorieDepense.Semence,
            Description = "Boutures de manioc",
            Montant = 20000,
            Date = DateTime.Today.AddDays(-199)
        });
        depenseService.Ajouter(new Depense
        {
            CultureId = manioc.Id,
            Categorie = CategorieDepense.MainOeuvre,
            Description = "Plantation",
            Montant = 45000,
            Date = DateTime.Today.AddDays(-195)
        });
        depenseService.Ajouter(new Depense
        {
            CultureId = tomate.Id,
            Categorie = CategorieDepense.Engrais,
            Description = "Engrais NPK",
            Montant = 60000,
            Date = DateTime.Today.AddDays(-85)
        });
        depenseService.Ajouter(new Depense
        {
            CultureId = tomate.Id,
            Categorie = CategorieDepense.Sarclage,
            Description = "Sarclage",
            Montant = 35000,
            Date = DateTime.Today.AddDays(-60)
        });
        depenseService.Ajouter(new Depense
        {
            CultureId = piment.Id,
            Categorie = CategorieDepense.Semence,
            Description = "Semences de piment",
            Montant = 15000,
            Date = DateTime.Today.AddDays(-39)
        });

        // 6. Récoltes (pour que les rendements soient visibles)
        recolteService.Ajouter(new Recolte
        {
            CultureId = mais.Id,
            QuantiteKg = 2400,
            Date = DateTime.Today.AddDays(-2)
        });
        recolteService.Ajouter(new Recolte
        {
            CultureId = manioc.Id,
            QuantiteKg = 8000,
            Date = DateTime.Today.AddDays(-10)
        });
        recolteService.Ajouter(new Recolte
        {
            CultureId = tomate.Id,
            QuantiteKg = 3200,
            Date = DateTime.Today.AddDays(-1)
        });
        recolteService.Ajouter(new Recolte
        {
            CultureId = piment.Id,
            QuantiteKg = 450,
            Date = DateTime.Today.AddDays(-5)
        });
    }
}