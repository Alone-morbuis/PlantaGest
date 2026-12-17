using PlantaGest.Exceptions;

namespace PlantaGest.Api;

/// <summary>Transforme les erreurs métier en codes HTTP clairs (partagé par tous les endpoints).</summary>
public static class ApiHelper
{
    public static IResult Executer(Func<IResult> action)
    {
        try
        {
            return action();
        }
        catch (EntiteIntrouvableException ex)
        {
            return Results.NotFound(new { erreur = ex.Message });            // 404
        }
        catch (SuppressionImpossibleException ex)
        {
            return Results.Conflict(new { erreur = ex.Message });            // 409
        }
        catch (AgriculteurDejaExistantException ex)
        {
            return Results.Conflict(new { erreur = ex.Message });            // 409
        }
        catch (PlantaGestException ex)
        {
            return Results.BadRequest(new { erreur = ex.Message });          // 400
        }
    }
}
