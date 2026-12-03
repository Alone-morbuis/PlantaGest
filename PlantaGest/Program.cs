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

app.MapGet("/api/agriculteur", () => {
    try { return Results.Ok(agriculteurService.Obtenir()); }
    catch (Exception ex) { return Results.NotFound(new { message = ex.Message }); }
});
app.MapGet("/api/bailleurs", () => Results.Ok(bailleurService.ObtenirTous()));
app.MapGet("/api/bailleurs/recherche", (string nom) => Results.Ok(bailleurService.Rechercher(nom)));
app.MapGet("/api/parcelles", () => Results.Ok(parcelleService.ObtenirToutes()));
app.MapGet("/api/parcelles/recherche", (string texte) => Results.Ok(parcelleService.Rechercher(texte)));
app.MapGet("/api/cultures", () => Results.Ok(cultureService.ObtenirToutes()));
app.MapGet("/api/cultures/pretes", () => Results.Ok(cultureService.PretesARecolter()));
app.MapGet("/api/depenses", () => Results.Ok(depenseService.ObtenirToutes()));
app.MapGet("/api/recoltes", () => Results.Ok(recolteService.ObtenirToutes()));

app.MapPost("/api/bailleurs", (Bailleur bailleur) =>
{
    try { return Results.Ok(bailleurService.Ajouter(bailleur)); }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});
app.MapPost("/api/parcelles", (Parcelle parcelle) =>
{
    try { return Results.Ok(parcelleService.Ajouter(parcelle)); }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});
app.MapPost("/api/cultures", (Culture culture) =>
{
    try { return Results.Ok(cultureService.Ajouter(culture)); }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});
app.MapPost("/api/depenses", (Depense depense) =>
{
    try { return Results.Ok(depenseService.Ajouter(depense)); }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});
app.MapPost("/api/recoltes", (Recolte recolte) =>
{
    try { return Results.Ok(recolteService.Ajouter(recolte)); }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});

app.MapGet("/api/rendements/cultures/{id:int}", (int id) =>
{
    try { return Results.Ok(new { cultureId = id, rendementKgHa = rendementService.RendementCulture(id) }); }
    catch (Exception ex) { return Results.NotFound(new { message = ex.Message }); }
});
app.MapGet("/api/rendements/parcelles/{id:int}", (int id) =>
{
    try { return Results.Ok(new { parcelleId = id, rendementKgHa = rendementService.RendementParcelle(id) }); }
    catch (Exception ex) { return Results.NotFound(new { message = ex.Message }); }
});
app.MapGet("/api/rendements/types", () => Results.Ok(rendementService.RendementMoyenParType()));
app.MapGet("/api/rendements/classement-cultures", () => Results.Ok(rendementService.ClassementCultures()));
app.MapGet("/api/rendements/classement-parcelles", () => Results.Ok(rendementService.ClassementParcelles()));
app.MapGet("/api/rendements/annees", () => Results.Ok(rendementService.RendementParAnnee()));

app.MapGet("/api/bailleurs/{id:int}", (int id) =>
{
    try { return Results.Ok(bailleurService.Obtenir(id)); }
    catch (Exception ex) { return Results.NotFound(new { message = ex.Message }); }
});
app.MapPut("/api/bailleurs/{id:int}", (int id, Bailleur bailleur) =>
{
    try { bailleur.Id = id; return Results.Ok(bailleurService.Modifier(bailleur)); }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});
app.MapDelete("/api/bailleurs/{id:int}", (int id) =>
{
    try { bailleurService.Supprimer(id); return Results.NoContent(); }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});
app.MapGet("/api/bailleurs/{id:int}/parcelles", (int id) =>
{
    try { return Results.Ok(bailleurService.ObtenirParcelles(id)); }
    catch (Exception ex) { return Results.NotFound(new { message = ex.Message }); }
});
app.MapGet("/api/bailleurs/{id:int}/loyers", (int id) =>
{
    try { return Results.Ok(new { bailleurId = id, totalLoyers = bailleurService.ObtenirTotalLoyers(id) }); }
    catch (Exception ex) { return Results.NotFound(new { message = ex.Message }); }
});

app.MapGet("/api/parcelles/{id:int}", (int id) =>
{
    var parcelle = parcelleService.ObtenirToutes().FirstOrDefault(p => p.Id == id);
    return parcelle is null ? Results.NotFound(new { message = "Parcelle introuvable." }) : Results.Ok(parcelle);
});
app.MapPut("/api/parcelles/{id:int}", (int id, Parcelle parcelle) =>
{
    try { parcelle.Id = id; return Results.Ok(parcelleService.Modifier(parcelle)); }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});
app.MapDelete("/api/parcelles/{id:int}", (int id) =>
{
    try { parcelleService.Supprimer(id); return Results.NoContent(); }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});
app.MapGet("/api/parcelles/{id:int}/surface-disponible", (int id) =>
{
    try { return Results.Ok(new { parcelleId = id, surfaceDisponibleHa = parcelleService.SurfaceDisponible(id) }); }
    catch (Exception ex) { return Results.NotFound(new { message = ex.Message }); }
});

app.MapGet("/api/cultures/{id:int}", (int id) =>
{
    try { return Results.Ok(cultureService.Obtenir(id)); }
    catch (Exception ex) { return Results.NotFound(new { message = ex.Message }); }
});
app.MapPut("/api/cultures/{id:int}", (int id, Culture culture) =>
{
    try { culture.Id = id; return Results.Ok(cultureService.Modifier(culture)); }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});
app.MapDelete("/api/cultures/{id:int}", (int id) =>
{
    try { cultureService.Supprimer(id); return Results.NoContent(); }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});

app.MapGet("/api/depenses/totaux-par-categorie", () => Results.Ok(depenseService.TotauxParCategorie()));
app.MapDelete("/api/depenses/{id:int}", (int id) =>
{
    try { depenseService.Supprimer(id); return Results.NoContent(); }
    catch (Exception ex) { return Results.NotFound(new { message = ex.Message }); }
});
app.MapDelete("/api/recoltes/{id:int}", (int id) =>
{
    try { recolteService.Supprimer(id); return Results.NoContent(); }
    catch (Exception ex) { return Results.NotFound(new { message = ex.Message }); }
});

var apiTask = app.RunAsync();

Console.WriteLine("PlantaGest démarre...");
Console.WriteLine("API disponible sur http://localhost:5080");

var controller = new MainController(new ConsoleView(), agriculteurService, bailleurService,
    parcelleService, cultureService, depenseService, recolteService, rendementService);
controller.Executer();

await app.StopAsync();
await apiTask;
