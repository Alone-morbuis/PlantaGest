namespace PlantaGest.Models;

public class Bailleur : IEntite
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
}
