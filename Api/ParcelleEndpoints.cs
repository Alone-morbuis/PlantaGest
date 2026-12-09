using PlantaGest.Models;
using PlantaGest.Services;

namespace PlantaGest.Api;

public static class ParcelleEndpoints
{
    public static void MapParcelleEndpoints(this IEndpointRouteBuilder app)
    {
        // GET /api/parcelles            -> toutes les parcelles
        // GET /api/parcelles?statut=Louee -> filtre par statut (Propre ou Louee)
        app.MapGet("/api/parcelles", (IParcelleService service, string? statut) =>
        {
            if (string.IsNullOrWhiteSpace(statut))
                return Results.Ok(service.Lister());

            if (!Enum.TryParse<StatutParcelle>(statut, ignoreCase: true, out var s))
                return Results.BadRequest(new { erreur = "Statut invalide : utilisez Propre ou Louee." });

            return Results.Ok(service.ListerParStatut(s));
        });
    }
}
