namespace PlantaGest.Models;

public enum CategorieDepense
{
    Semence,
    Sarclage,
    Traitement,
    Engrais,
    MainOeuvre,
    Transport,
    Autre
}

/// <summary>
/// Représente une dépense effectuée pour une culture.
/// </summary>
public class Depense
{
    public int Id { get; set; }
    public int CultureId { get; set; }
    public CategorieDepense Categorie { get; set; }
    public string Description { get; set; } = "";
    public decimal Montant { get; set; }
    public DateTime Date { get; set; }
}
