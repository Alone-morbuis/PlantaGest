using PlantaGest.Services;

namespace PlantaGest.Api;

public static class RendementEndpoints
{
    public static void MapRendementEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/rendements").WithTags("Rendements");

        g.MapGet("/cultures/{id:int}", (int id, IRendementService s) =>
            ApiHelper.Executer(() => Results.Ok(s.CalculerPourCulture(id))))
         .WithSummary("Rendement d'une culture (kg/ha)");

        g.MapGet("/parcelles/{id:int}", (int id, IRendementService s) =>
            ApiHelper.Executer(() => Results.Ok(s.CalculerPourParcelle(id))))
         .WithSummary("Rendement d'une parcelle (kg/ha)");

        g.MapGet("/types", (IRendementService s) => Results.Ok(s.RendementMoyenParType()))
         .WithSummary("Rendement moyen par type de culture");

        g.MapGet("/classement-cultures", (IRendementService s) => Results.Ok(s.ClassementCultures()))
         .WithSummary("Cultures classées par rendement");

        g.MapGet("/classement-parcelles", (IRendementService s) => Results.Ok(s.ClassementParcelles()))
         .WithSummary("Parcelles classées par rendement");

        g.MapGet("/annees", (IRendementService s) => Results.Ok(s.RendementParAnnee()))
         .WithSummary("Rendement par année");
    }
}
