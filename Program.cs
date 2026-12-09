using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PlantaGest.Controllers;
using PlantaGest.Models;
using PlantaGest.Repositories;
using PlantaGest.Services;
using PlantaGest.Views;

var builder = WebApplication.CreateBuilder(args);

var agriculteurs = new InMemoryRepository<Agriculteur>();
var bailleurs = new InMemoryRepository<Bailleur>();
var parcelles = new InMemoryRepository<Parcelle>();
var cultures = new InMemoryRepository<Culture>();
var depenses = new InMemoryRepository<Depense>();
var recoltes = new InMemoryRepository<Recolte>();

var agriculteurService = new AgriculteurService(agriculteurs);
var bailleurService = new BailleurService(bailleurs, parcelles);
var parcelleService = new ParcelleService(parcelles, cultures, bailleurs);
var cultureService = new CultureService(cultures, parcelles, depenses, recoltes);
var depenseService = new DepenseService(depenses, cultures);
var recolteService = new RecolteService(recoltes, cultures);
var rendementService = new RendementService(cultures, parcelles, recoltes);

// Chargement de démonstration.
try
{
    agriculteurService.Creer(new Agriculteur { Nom = "Konan", Prenom = "Yao", Telephone = "0700000000", Localite = "Yamoussoukro" });
}
catch { }
var maraicher = bailleurService.Ajouter(new Bailleur { Nom = "Famille Traoré", Telephone = "0101020304" });
var p1 = parcelleService.Ajouter(new Parcelle { Nom = "Nord", SuperficieHa = 3.5, Localisation = "Bouaké", Statut = StatutParcelle.Propre, AgriculteurId = 1 });
var p2 = parcelleService.Ajouter(new Parcelle { Nom = "Sud", SuperficieHa = 5, Localisation = "Korhogo", Statut = StatutParcelle.Louee, CoutLocation = 750000, BailleurId = maraicher.Id, AgriculteurId = 1 });
var c1 = cultureService.Ajouter(new Culture { ParcelleId = p1.Id, Nom = "Maïs", SuperficieOccupeeHa = 2, DateSemis = DateTime.Today.AddDays(-60), CycleJours = 110 });
var c2 = cultureService.Ajouter(new Culture { ParcelleId = p2.Id, Nom = "Manioc", SuperficieOccupeeHa = 3, DateSemis = DateTime.Today.AddDays(-30), CycleJours = 300 });
var c3 = cultureService.Ajouter(new Culture { ParcelleId = p2.Id, Nom = "Cacao", SuperficieOccupeeHa = 1.5, DateSemis = DateTime.Today.AddDays(-365), CycleJours = 730 });
depenseService.Ajouter(new Depense { CultureId = c1.Id, Categorie = CategorieDepense.Semence, Description = "Semences améliorées", Montant = 125000, Date = DateTime.Today.AddDays(-55) });
depenseService.Ajouter(new Depense { CultureId = c1.Id, Categorie = CategorieDepense.Engrais, Description = "Engrais NPK", Montant = 90000, Date = DateTime.Today.AddDays(-40) });
recolteService.Ajouter(new Recolte { CultureId = c1.Id, Date = DateTime.Today.AddDays(-5), QuantiteKg = 6200 });
recolteService.Ajouter(new Recolte { CultureId = c2.Id, Date = DateTime.Today, QuantiteKg = 7800 });

var app = builder.Build();
app.Urls.Add("http://localhost:5080");

PlantaGest.Api.ApiEndpoints.MapPlantaGestApi(app, agriculteurService, bailleurService, parcelleService, cultureService, depenseService, recolteService, rendementService);

var apiTask = app.RunAsync();

Console.WriteLine("PlantaGest démarre...");
Console.WriteLine("API disponible sur http://localhost:5080");

var controller = new MainController(new ConsoleView(), agriculteurService, bailleurService,
    parcelleService, cultureService, depenseService, recolteService, rendementService);
controller.Executer();

await app.StopAsync();
await apiTask;
