using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Services;

namespace PlantaGest.Api;

public static class DepenseEndpoints
{
    public static void MapDepenseEndpoints(this IEndpointRouteBuilder app)
    {
        // GET /api/depenses
        // GET /api/depenses?culture=1&categorie=Semence
        app.MapGet("/api/depenses", (IDepenseService service, int? culture, string? categorie) =>
        {
            List<Depense> depenses = culture is null ? service.Lister() : service.ListerParCulture(culture.Value);

            if (!string.IsNullOrWhiteSpace(categorie))
            {
                if (!Enum.TryParse<CategorieDepense>(categorie, ignoreCase: true, out var cat))
                    return Results.BadRequest(new { erreur = "Catégorie invalide." });

                depenses = depenses.Where(d => d.Categorie == cat).ToList();
            }

            return Results.Ok(depenses);
        });

        // POST /api/depenses   (corps JSON : cultureId, categorie, description, montant, date)
        app.MapPost("/api/depenses", (Depense depense, IDepenseService service) =>
        {
            try
            {
                var cree = service.Ajouter(depense);
                return Results.Created($"/api/depenses/{cree.Id}", cree);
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
