using PlantaGest.Models;
using PlantaGest.Services;

namespace PlantaGest.Api;

public static class DepenseEndpoints
{
    public static void MapDepenseEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/depenses").WithTags("Dépenses");

        g.MapGet("/", (IDepenseService s, int? culture, string? categorie) =>
            ApiHelper.Executer(() =>
            {
                List<Depense> depenses = culture is null ? s.Lister() : s.ListerParCulture(culture.Value);

                if (!string.IsNullOrWhiteSpace(categorie))
                {
                    if (!Enum.TryParse<CategorieDepense>(categorie, ignoreCase: true, out var cat))
                        return Results.BadRequest(new { erreur = "Catégorie invalide." });

                    depenses = depenses.Where(d => d.Categorie == cat).ToList();
                }

                return Results.Ok(depenses);
            }))
         .WithSummary("Lister les dépenses (filtres : culture, categorie)");

        g.MapGet("/totaux", (IDepenseService s, int? culture) =>
            culture is null
                ? Results.Ok(s.TotalParCategorie())
                : Results.Ok(new { cultureId = culture.Value, total = s.TotalParCulture(culture.Value) }))
         .WithSummary("Totaux : par catégorie, ou total d'une culture (?culture=1)");

        g.MapGet("/{id:int}", (int id, IDepenseService s) =>
            ApiHelper.Executer(() => Results.Ok(s.ObtenirParId(id))))
         .WithSummary("Consulter une dépense");

        g.MapPost("/", (Depense depense, IDepenseService s) =>
            ApiHelper.Executer(() =>
            {
                var cree = s.Ajouter(depense);
                return Results.Created($"/api/depenses/{cree.Id}", cree);
            }))
         .WithSummary("Ajouter une dépense");

        g.MapDelete("/{id:int}", (int id, IDepenseService s) =>
            ApiHelper.Executer(() =>
            {
                s.Supprimer(id);
                return Results.NoContent();
            }))
         .WithSummary("Supprimer une dépense");
    }
}
