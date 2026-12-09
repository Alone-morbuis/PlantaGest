namespace PlantaGest.Models;

public class Agriculteur : IEntite
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public string Localite { get; set; } = string.Empty;
    public DateTime DateInscription { get; set; } = DateTime.Now;

    public string NomComplet() => $"{Prenom} {Nom}".Trim();
}
