namespace PlantaGest.Models;

public enum StatutCulture
{
    EnCours,
    Recoltee,
    Abandonnee
}

/// <summary>
/// Représente une culture plantée sur une parcelle.
/// </summary>
public class Culture
{
    public int Id { get; set; }
    public int ParcelleId { get; set; }
    public string Nom { get; set; } = "";
    public double SuperficieOccupeeHa { get; set; }
    public DateTime DateSemis { get; set; }
    public int CycleJours { get; set; }
    public StatutCulture Statut { get; set; } = StatutCulture.EnCours;

    // RG4 : la date de récolte prévue est DateSemis + CycleJours
    public DateTime DateRecoltePrevue => DateSemis.AddDays(CycleJours);
}
