using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Services;

namespace PlantaGest.Api;

public static class RecolteEndpoints
{
    public static void MapRecolteEndpoints(this IEndpointRouteBuilder app)
    {
        // GET /api/recoltes
        // GET /api/recoltes?culture=1
        app.MapGet("/api/recoltes", (IRecolteService service, int? culture) =>
            Results.Ok(culture is null ? service.Lister() : service.ListerParCulture(culture.Value)));

        // POST /api/recoltes   (corps JSON : cultureId, date, quantiteKg)
        app.MapPost("/api/recoltes", (Recolte recolte, IRecolteService service) =>
        {
            try
            {
                var cree = service.Ajouter(recolte);
                return Results.Created($"/api/recoltes/{cree.Id}", cree);
            }
            catch (EntiteIntrouvableException ex)
            {
                return Results.NotFound(new { erreur = ex.Message });
            }
            catch (PlantaGestException ex)
            {
                return Results.BadRequest(new { erreur = ex.Message });
            }
        });
    }
}
