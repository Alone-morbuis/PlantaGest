using PlantaGest.Models;

namespace PlantaGest.Services;

public interface IRendementService
{
    /// <summary>Rendement d'une culture (lève EntiteIntrouvableException si elle n'existe pas).</summary>
    Rendement CalculerPourCulture(int cultureId);

    /// <summary>Rendement d'une parcelle : total récolté de ses cultures / surface occupée par ces cultures.</summary>
    Rendement CalculerPourParcelle(int parcelleId);

    /// <summary>Rendement moyen de chaque type de culture (tous les maïs, tous les manioc...).</summary>
    List<Rendement> RendementMoyenParType();

    List<Rendement> ClassementCultures();
    List<Rendement> ClassementParcelles();

    /// <summary>Rendement de chaque année, d'après la date des récoltes.</summary>
    List<Rendement> RendementParAnnee();
}
