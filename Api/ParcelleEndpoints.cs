using PlantaGest.Models;
using PlantaGest.Services;

namespace PlantaGest.Api;

public static class ParcelleEndpoints
{
    public static void MapParcelleEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/parcelles").WithTags("Parcelles");

        g.MapGet("/", (IParcelleService s, string? statut, string? recherche) =>
            ApiHelper.Executer(() =>
            {
                if (!string.IsNullOrWhiteSpace(recherche))
                    return Results.Ok(s.Rechercher(recherche));

                if (string.IsNullOrWhiteSpace(statut))
                    return Results.Ok(s.Lister());

                if (!Enum.TryParse<StatutParcelle>(statut, ignoreCase: true, out var st))
                    return Results.BadRequest(new { erreur = "Statut invalide : utilisez Propre ou Louee." });

                return Results.Ok(s.ListerParStatut(st));
            }))
         .WithSummary("Lister les parcelles (filtres : statut, recherche)");

        g.MapGet("/{id:int}", (int id, IParcelleService s) =>
            ApiHelper.Executer(() => Results.Ok(s.ObtenirParId(id))))
         .WithSummary("Consulter une parcelle");

        g.MapGet("/{id:int}/surface-disponible", (int id, IParcelleService s) =>
            ApiHelper.Executer(() => Results.Ok(new { parcelleId = id, surfaceDisponibleHa = s.SurfaceDisponible(id) })))
         .WithSummary("Surface encore disponible sur une parcelle");

        g.MapPost("/", (Parcelle parcelle, IParcelleService s) =>
            ApiHelper.Executer(() =>
            {
                var cree = s.Ajouter(parcelle);
                return Results.Created($"/api/parcelles/{cree.Id}", cree);
            }))
         .WithSummary("Ajouter une parcelle (le profil de l'exploitant doit exister)");

        g.MapPut("/{id:int}", (int id, Parcelle parcelle, IParcelleService s) =>
            ApiHelper.Executer(() =>
            {
                parcelle.Id = id;
                return Results.Ok(s.Modifier(parcelle));
            }))
         .WithSummary("Modifier une parcelle");

        g.MapDelete("/{id:int}", (int id, IParcelleService s) =>
            ApiHelper.Executer(() =>
            {
                s.Supprimer(id);
                return Results.NoContent();
            }))
         .WithSummary("Supprimer une parcelle (refusé si elle contient des cultures)");
    }
}
