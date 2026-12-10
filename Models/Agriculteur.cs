namespace PlantaGest.Models;

/// <summary>
/// Représente le profil de l'exploitant agricole.
/// </summary>
public class Agriculteur
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public string Prenom { get; set; } = "";
    public string Telephone { get; set; } = "";
    public string Localite { get; set; } = "";
    public DateTime DateInscription { get; set; }
}
