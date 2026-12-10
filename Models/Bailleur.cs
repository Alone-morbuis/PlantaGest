namespace PlantaGest.Models;

/// <summary>
/// Représente un bailleur qui loue des parcelles à l'exploitant.
/// </summary>
public class Bailleur
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public string Telephone { get; set; } = "";
}
