using PlantaGest.Models;

namespace PlantaGest.Views;

public class RendementView
{
    public int AfficherMenu() =>
        ConsoleUi.Menu("Rendement (kg/ha)",
        [
            "Rendement d'une culture",
            "Rendement d'une parcelle",
            "Rendement moyen par type de culture",
            "Classement des cultures",
            "Classement des parcelles",
            "Rendement par année",
        ]);

    public int LireIdCulture(List<Culture> cultures)
    {
        ConsoleUi.TitreSection("Cultures");
        ConsoleUi.Tableau(
            ["Id", "Culture", "Parcelle", "Surface (ha)"],
            cultures.Select(c => new[]
            {
                c.Id.ToString(),
                c.Nom,
                c.ParcelleId.ToString(),
                c.SuperficieOccupeeHa.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
            }).ToList(),
            droite: [true, false, true, true]);
        return ConsoleHelper.LireEntier("Id de la culture");
    }

    public int LireIdParcelle(List<Parcelle> parcelles)
    {
        ConsoleUi.TitreSection("Parcelles");
        ConsoleUi.Tableau(
            ["Id", "Nom", "Surface (ha)"],
            parcelles.Select(p => new[]
            {
                p.Id.ToString(),
                p.Nom,
                p.SuperficieHa.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
            }).ToList(),
            droite: [true, false, true]);
        return ConsoleHelper.LireEntier("Id de la parcelle");
    }

    public void AfficherRendements(string titre, List<Rendement> rendements)
    {
        Console.WriteLine();
        if (rendements.Count == 0)
        {
            ConsoleUi.Avertissement("Aucune donnée à afficher.");
            return;
        }

        ConsoleUi.TitreSection(titre);

        var couleurs = new Dictionary<(int, int), ConsoleColor>();
        for (int i = 0; i < rendements.Count; i++)
            couleurs[(i, 4)] = ConsoleUi.Primaire;   // colonne rendement en vert

        ConsoleUi.Tableau(
            ["#", "Libellé", "Récolté (kg)", "Surface (ha)", "Rendement (kg/ha)"],
            rendements.Select((r, i) => new[]
            {
                (i + 1).ToString(),
                r.Libelle,
                r.TotalRecolteKg.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture),
                r.SurfaceHa.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture),
                r.RendementKgHa.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
            }).ToList(),
            couleurs,
            droite: [true, false, true, true, true]);
    }

    public void AfficherErreur(string message) => ConsoleHelper.AfficherErreur(message);
    public void AfficherSucces(string message) => ConsoleHelper.AfficherSucces(message);
    public void Pause() => ConsoleHelper.Pause();
}
