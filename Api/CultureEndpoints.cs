using PlantaGest.Models;
using PlantaGest.Services;

namespace PlantaGest.Api;

public static class CultureEndpoints
{
    public static void MapCultureEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/cultures").WithTags("Cultures");

        g.MapGet("/", (ICultureService s, string? nom, int? parcelle) =>
            Results.Ok(
                !string.IsNullOrWhiteSpace(nom) ? s.RechercherParNom(nom)
                : parcelle is not null ? s.ListerParParcelle(parcelle.Value)
                : s.Lister()))
         .WithSummary("Lister les cultures (filtres : nom, parcelle)");

        g.MapGet("/pretes", (ICultureService s, int? jours) =>
            Results.Ok(s.ListerPretes(jours ?? 7)))
         .WithSummary("Cultures prêtes à récolter (par défaut dans les 7 jours)");

        g.MapGet("/{id:int}", (int id, ICultureService s) =>
            ApiHelper.Executer(() => Results.Ok(s.ObtenirParId(id))))
         .WithSummary("Consulter une culture");

        g.MapPost("/", (Culture culture, ICultureService s) =>
            ApiHelper.Executer(() =>
            {
                var cree = s.Ajouter(culture);
                return Results.Created($"/api/cultures/{cree.Id}", cree);
            }))
         .WithSummary("Ajouter une culture (semis)");

        g.MapPut("/{id:int}", (int id, Culture culture, ICultureService s) =>
            ApiHelper.Executer(() =>
            {
                culture.Id = id;
                return Results.Ok(s.Modifier(culture));
            }))
         .WithSummary("Modifier une culture (y compris son statut)");

        g.MapDelete("/{id:int}", (int id, ICultureService s) =>
            ApiHelper.Executer(() =>
            {
                s.Supprimer(id);
                return Results.NoContent();
            }))
         .WithSummary("Supprimer une culture (refusé si elle a des dépenses ou des récoltes)");
    }
}
