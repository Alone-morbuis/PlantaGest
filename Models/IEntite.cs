namespace PlantaGest.Models;

/// <summary>Toute entité stockée dans un repository possède un identifiant.</summary>
public interface IEntite
{
    int Id { get; set; }
}
