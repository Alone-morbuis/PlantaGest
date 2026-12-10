using PlantaGest.Exceptions;
using PlantaGest.Services;

namespace PlantaGest.Api;

public static class RendementEndpoints
{
    public static void MapRendementEndpoints(this IEndpointRouteBuilder app)
    {
        var groupe = app.MapGroup("/api/rendements");

        // GET /api/rendements/cultures/{id}
        groupe.MapGet("/cultures/{id:int}", (int id, IRendementService service) =>
            Executer(() => service.CalculerPourCulture(id)));

        // GET /api/rendements/parcelles/{id}
        groupe.MapGet("/parcelles/{id:int}", (int id, IRendementService service) =>
            Executer(() => service.CalculerPourParcelle(id)));

        // GET /api/rendements/types
        groupe.MapGet("/types", (IRendementService service) =>
            Results.Ok(service.RendementMoyenParType()));

        // GET /api/rendements/classement-cultures
        groupe.MapGet("/classement-cultures", (IRendementService service) =>
            Results.Ok(service.ClassementCultures()));

        // GET /api/rendements/classement-parcelles
        groupe.MapGet("/classement-parcelles", (IRendementService service) =>
            Results.Ok(service.ClassementParcelles()));
    }

    /// <summary>Exécute un calcul et transforme l'erreur « introuvable » en réponse 404.</summary>
    private static IResult Executer<T>(Func<T> calcul)
    {
        try
        {
            return Results.Ok(calcul());
        }
        catch (EntiteIntrouvableException ex)
        {
            return Results.NotFound(new { erreur = ex.Message });
        }
    }
}
