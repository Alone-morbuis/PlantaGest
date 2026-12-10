namespace PlantaGest.Models;

/// <summary>
/// Résultat d'un calcul de rendement. Il est calculé à la demande et n'est pas stocké
/// dans un repository : Id reste donc à 0.
/// </summary>
public class Rendement
{
    public int Id { get; set; }
    public PorteeRendement Portee { get; set; }
    public int? CultureId { get; set; }
    public int? ParcelleId { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public double TotalRecolteKg { get; set; }
    public double SurfaceHa { get; set; }
    public double RendementKgHa { get; set; }
    public DateTime DateCalcul { get; set; } = DateTime.Now;

    /// <summary>Rendement (kg/ha) = total récolté (kg) / surface (ha). Retourne 0 si la surface est nulle.</summary>
    public double Calculer()
    {
        RendementKgHa = SurfaceHa > 0 ? Math.Round(TotalRecolteKg / SurfaceHa, 2) : 0;
        DateCalcul = DateTime.Now;
        return RendementKgHa;
    }
}
