namespace PlantaGest.Exceptions;

// Erreurs communes à toutes les fonctionnalités.

/// <summary>Classe mère des erreurs métier : permet de les attraper toutes d'un coup.</summary>
public class PlantaGestException : Exception
{
    public PlantaGestException(string message) : base(message) { }
}

public class EntiteIntrouvableException : PlantaGestException
{
    public EntiteIntrouvableException(string entite, int id)
        : base($"{entite} introuvable (Id = {id}).") { }
}

public class SuppressionImpossibleException : PlantaGestException
{
    public SuppressionImpossibleException(string message = "Suppression impossible : des éléments liés existent.")
        : base(message) { }
}

public class MontantInvalideException : PlantaGestException
{
    public MontantInvalideException(string message = "Le montant est invalide (il doit être strictement positif).")
        : base(message) { }
}
