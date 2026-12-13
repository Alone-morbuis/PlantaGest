using PlantaGest.Models;
using PlantaGest.Services;

namespace PlantaGest.Api;

public static class AgriculteurEndpoints
{
    public static void MapAgriculteurEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/agriculteur").WithTags("Profil de l'exploitant");

        g.MapGet("/", (IAgriculteurService s) =>
            ApiHelper.Executer(() =>
            {
                var profil = s.ObtenirProfil();
                return profil is null
                    ? Results.NotFound(new { erreur = "Aucun profil n'a encore été créé." })
                    : Results.Ok(profil);
            }))
         .WithSummary("Consulter le profil de l'exploitant");

        g.MapPost("/", (Agriculteur agriculteur, IAgriculteurService s) =>
            ApiHelper.Executer(() =>
            {
                var cree = s.Creer(agriculteur);
                return Results.Created("/api/agriculteur", cree);
            }))
         .WithSummary("Créer le profil (un seul profil est possible)");

        g.MapPut("/", (Agriculteur agriculteur, IAgriculteurService s) =>
            ApiHelper.Executer(() => Results.Ok(s.Modifier(agriculteur))))
         .WithSummary("Modifier le profil");
    }
}
