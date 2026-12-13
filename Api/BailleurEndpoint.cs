using PlantaGest.Models;
using PlantaGest.Services;

namespace PlantaGest.Api;

public static class BailleurEndpoints
{
    public static void MapBailleurEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/bailleurs").WithTags("Bailleurs");

        g.MapGet("/", (IBailleurService s, string? nom) =>
            Results.Ok(string.IsNullOrWhiteSpace(nom) ? s.Lister() : s.RechercherParNom(nom)))
         .WithSummary("Lister les bailleurs (filtre : nom)");

        g.MapGet("/{id:int}", (int id, IBailleurService s) =>
            ApiHelper.Executer(() => Results.Ok(s.ObtenirParId(id))))
         .WithSummary("Consulter un bailleur");

        g.MapGet("/{id:int}/parcelles", (int id, IBailleurService s) =>
            ApiHelper.Executer(() => Results.Ok(new
            {
                bailleur = s.ObtenirParId(id),
                parcelles = s.ParcellesDuBailleur(id),
                totalLoyers = s.TotalLoyers(id)
            })))
         .WithSummary("Parcelles d'un bailleur et total des loyers");

        g.MapPost("/", (Bailleur bailleur, IBailleurService s) =>
            ApiHelper.Executer(() =>
            {
                var cree = s.Ajouter(bailleur);
                return Results.Created($"/api/bailleurs/{cree.Id}", cree);
            }))
         .WithSummary("Ajouter un bailleur");

        g.MapPut("/{id:int}", (int id, Bailleur bailleur, IBailleurService s) =>
            ApiHelper.Executer(() =>
            {
                bailleur.Id = id;
                return Results.Ok(s.Modifier(bailleur));
            }))
         .WithSummary("Modifier un bailleur");

        g.MapDelete("/{id:int}", (int id, IBailleurService s) =>
            ApiHelper.Executer(() =>
            {
                s.Supprimer(id);
                return Results.NoContent();
            }))
         .WithSummary("Supprimer un bailleur (refusé s'il a encore des parcelles)");
    }
}
