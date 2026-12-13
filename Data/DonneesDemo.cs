using PlantaGest.Models;
using PlantaGest.Services;

namespace PlantaGest.Data;

/// <summary>Jeu de données de démonstration (facultatif) : passe par les services, donc par leurs validations.</summary>
public static class DonneesDemo
{
    public static void Charger(IServiceProvider sp)
    {
        var agriculteurs = sp.GetRequiredService<IAgriculteurService>();
        var bailleurs = sp.GetRequiredService<IBailleurService>();
        var parcelles = sp.GetRequiredService<IParcelleService>();
        var cultures = sp.GetRequiredService<ICultureService>();
        var depenses = sp.GetRequiredService<IDepenseService>();
        var recoltes = sp.GetRequiredService<IRecolteService>();

        var jour = DateTime.Today;

        agriculteurs.Creer(new Agriculteur { Nom = "Nkou", Prenom = "Paul", Telephone = "677000000", Localite = "Mbanga" });

        bailleurs.Ajouter(new Bailleur { Nom = "Mme Ngo Bayiha", Telephone = "677000001" });   // Id 1
        bailleurs.Ajouter(new Bailleur { Nom = "M. Fotso", Telephone = "677000002" });         // Id 2

        parcelles.Ajouter(new Parcelle { Nom = "Parcelle Nord", SuperficieHa = 3.0, Localisation = "Mbanga", Statut = StatutParcelle.Propre });                                  // 1
        parcelles.Ajouter(new Parcelle { Nom = "Parcelle Rivière", SuperficieHa = 2.0, Localisation = "Penja", Statut = StatutParcelle.Louee, BailleurId = 1, CoutLocation = 150000 }); // 2
        parcelles.Ajouter(new Parcelle { Nom = "Parcelle Colline", SuperficieHa = 4.0, Localisation = "Loum", Statut = StatutParcelle.Louee, BailleurId = 2, CoutLocation = 200000 });  // 3
        parcelles.Ajouter(new Parcelle { Nom = "Parcelle Sud", SuperficieHa = 1.5, Localisation = "Mbanga", Statut = StatutParcelle.Propre });                                    // 4

        cultures.Ajouter(new Culture { ParcelleId = 1, Nom = "Maïs", SuperficieOccupeeHa = 1.5, DateSemis = jour.AddDays(-100), CycleJours = 105 });     // 1 : prête dans 5 jours
        cultures.Ajouter(new Culture { ParcelleId = 1, Nom = "Manioc", SuperficieOccupeeHa = 1.5, DateSemis = jour.AddDays(-200), CycleJours = 300 });  // 2
        cultures.Ajouter(new Culture { ParcelleId = 2, Nom = "Maïs", SuperficieOccupeeHa = 2.0, DateSemis = jour.AddDays(-90), CycleJours = 100 });     // 3
        cultures.Ajouter(new Culture { ParcelleId = 3, Nom = "Cacao", SuperficieOccupeeHa = 2.5, DateSemis = jour.AddDays(-300), CycleJours = 365 });   // 4
        cultures.Ajouter(new Culture { ParcelleId = 3, Nom = "Manioc", SuperficieOccupeeHa = 1.5, DateSemis = jour.AddDays(-150), CycleJours = 300 });  // 5
        cultures.Ajouter(new Culture { ParcelleId = 4, Nom = "Haricot", SuperficieOccupeeHa = 1.5, DateSemis = jour.AddDays(-60), CycleJours = 75 });   // 6

        void AjouterDepense(int culture, CategorieDepense cat, string desc, decimal montant, int jours) =>
            depenses.Ajouter(new Depense { CultureId = culture, Categorie = cat, Description = desc, Montant = montant, Date = jour.AddDays(-jours) });

        AjouterDepense(1, CategorieDepense.Semence, "Semences de maïs", 25000, 99);
        AjouterDepense(1, CategorieDepense.Sarclage, "Premier sarclage", 30000, 70);
        AjouterDepense(1, CategorieDepense.Traitement, "Insecticide", 18000, 50);
        AjouterDepense(2, CategorieDepense.Semence, "Boutures de manioc", 20000, 199);
        AjouterDepense(2, CategorieDepense.MainOeuvre, "Plantation", 45000, 195);
        AjouterDepense(3, CategorieDepense.Engrais, "Engrais NPK", 60000, 85);
        AjouterDepense(3, CategorieDepense.Sarclage, "Sarclage", 35000, 60);
        AjouterDepense(4, CategorieDepense.Traitement, "Fongicide cacao", 40000, 200);
        AjouterDepense(5, CategorieDepense.Semence, "Boutures de manioc", 22000, 149);
        AjouterDepense(6, CategorieDepense.Semence, "Semences de haricot", 15000, 59);

        void AjouterRecolte(int culture, double kg, int jours) =>
            recoltes.Ajouter(new Recolte { CultureId = culture, QuantiteKg = kg, Date = jour.AddDays(-jours) });

        AjouterRecolte(1, 2400, 2);
        AjouterRecolte(2, 8000, 10);
        AjouterRecolte(3, 3200, 1);
        AjouterRecolte(4, 900, 20);
        AjouterRecolte(5, 7500, 5);
        AjouterRecolte(6, 1100, 3);
    }
}
