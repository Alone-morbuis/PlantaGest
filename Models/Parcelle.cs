namespace PlantaGest.Models;

public enum StatutParcelle
{
    Propre,
    Louee
}

/// <summary>
/// Représente une parcelle agricole (propre ou louée).
/// </summary>
public class Parcelle
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public double SuperficieHa { get; set; }
    public string Localisation { get; set; } = "";
    public StatutParcelle Statut { get; set; }
    public decimal CoutLocation { get; set; }
    public int AgriculteurId { get; set; }
    public int? BailleurId { get; set; }
}
