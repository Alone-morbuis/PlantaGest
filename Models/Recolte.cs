namespace PlantaGest.Models;

public class Recolte : IEntite
{
    public int Id { get; set; }
    public int CultureId { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public double QuantiteKg { get; set; }
}
