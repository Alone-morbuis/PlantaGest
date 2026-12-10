namespace PlantaGest.Models;

public class Depense : IEntite
{
    public int Id { get; set; }
    public int CultureId { get; set; }
    public CategorieDepense Categorie { get; set; } = CategorieDepense.Autre;
    public string Description { get; set; } = string.Empty;
    public decimal Montant { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
}
