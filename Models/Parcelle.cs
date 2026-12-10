
namespace PlantaGest.Models;

public class Parcelle : IEntite
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public double SuperficieHa { get; set; }
    public string Localisation { get; set; } = string.Empty;
    public StatutParcelle Statut { get; set; } = StatutParcelle.Propre;
    public decimal CoutLocation { get; set; }
    public int AgriculteurId { get; set; }
    public int? BailleurId { get; set; }

    public bool EstLouee() => Statut == StatutParcelle.Louee;
}
