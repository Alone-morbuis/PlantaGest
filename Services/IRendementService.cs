using PlantaGest.Models;

namespace PlantaGest.Services;

/// <summary>
/// Contrat des calculs de rendement agricole (en kg/ha).
/// </summary>
public interface IRendementService
{
    double RendementCulture(int cultureId);
    double RendementParcelle(int parcelleId);
    IReadOnlyDictionary<string, double> RendementMoyenParType();
    IReadOnlyList<(Culture Culture, double Rendement)> ClassementCultures();
    IReadOnlyList<(Parcelle Parcelle, double Rendement)> ClassementParcelles();
    IReadOnlyDictionary<int, double> RendementParAnnee();
}
