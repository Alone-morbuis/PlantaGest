using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using PlantaGest.Models;
using PlantaGest.Services;

namespace PlantaGest.Api;

/// <summary>
/// Regroupe toutes les routes de l'API REST PlantaGest.
/// </summary>
public static class ApiEndpoints
{
    public static void MapPlantaGestApi(
        this WebApplication app,
        IAgriculteurService agriculteurService,
        IBailleurService bailleurService,
        IParcelleService parcelleService,
        ICultureService cultureService,
        IDepenseService depenseService,
        IRecolteService recolteService,
        IRendementService rendementService)
    {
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
        app.MapPost("/api/recoltes", (Recolte recolte) =>s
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
    }
}
