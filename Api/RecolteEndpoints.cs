using PlantaGest.Models;
using PlantaGest.Services;

namespace PlantaGest.Api;

public static class RecolteEndpoints
{
    public static void MapRecolteEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/recoltes").WithTags("Récoltes");

        g.MapGet("/", (IRecolteService s, int? culture) =>
            Results.Ok(culture is null ? s.Lister() : s.ListerParCulture(culture.Value)))
         .WithSummary("Lister les récoltes (filtre : culture)");

        g.MapGet("/{id:int}", (int id, IRecolteService s) =>
            ApiHelper.Executer(() => Results.Ok(s.ObtenirParId(id))))
         .WithSummary("Consulter une récolte");

        g.MapPost("/", (Recolte recolte, IRecolteService s) =>
            ApiHelper.Executer(() =>
            {
                var cree = s.Ajouter(recolte);
                return Results.Created($"/api/recoltes/{cree.Id}", cree);
            }))
         .WithSummary("Ajouter une récolte");

        g.MapDelete("/{id:int}", (int id, IRecolteService s) =>
            ApiHelper.Executer(() =>
            {
                s.Supprimer(id);
                return Results.NoContent();
            }))
         .WithSummary("Supprimer une récolte");
    }
}
