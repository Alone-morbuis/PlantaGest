
namespace PlantaGest.Models;

public class Culture : IEntite
{
    public int Id { get; set; }
    public int ParcelleId { get; set; }
    public string Nom { get; set; } = string.Empty;
    public double SuperficieOccupeeHa { get; set; }
    public DateTime DateSemis { get; set; }
    public int CycleJours { get; set; }
    public StatutCulture Statut { get; set; } = StatutCulture.EnCours;

    /// <summary>RG4 : date de récolte prévue = date de semis + durée du cycle.</summary>
    public DateTime DateRecoltePrevue() => DateSemis.AddDays(CycleJours);

    /// <summary>Vrai si la culture est en cours et que la récolte est prévue dans les <paramref name="jours"/> prochains jours.</summary>
    public bool EstPrete(int jours) =>
        Statut == StatutCulture.EnCours && DateRecoltePrevue() <= DateTime.Now.AddDays(jours);
}
