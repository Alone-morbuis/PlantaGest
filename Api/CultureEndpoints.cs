using PlantaGest.Services;

namespace PlantaGest.Api;

public static class CultureEndpoints
{
    public static void MapCultureEndpoints(this IEndpointRouteBuilder app)
    {
        // GET /api/cultures            -> toutes les cultures
        // GET /api/cultures?nom=manioc -> recherche par nom
        app.MapGet("/api/cultures", (ICultureService service, string? nom) =>
            string.IsNullOrWhiteSpace(nom)
                ? Results.Ok(service.Lister())
                : Results.Ok(service.RechercherParNom(nom)));

        // GET /api/cultures/pretes            -> prêtes à récolter dans les 7 prochains jours
        // GET /api/cultures/pretes?jours=14   -> fenêtre personnalisée
        app.MapGet("/api/cultures/pretes", (ICultureService service, int? jours) =>
            Results.Ok(service.ListerPretes(jours ?? 7)));
    }
}
