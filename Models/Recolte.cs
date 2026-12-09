namespace PlantaGest.Models;

/// <summary>
/// Représente une récolte effectuée sur une culture.
/// </summary>
public class Recolte
{
    public int Id { get; set; }
    public int CultureId { get; set; }
    public DateTime Date { get; set; }
    public double QuantiteKg { get; set; }
}
