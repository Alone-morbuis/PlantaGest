namespace PlantaGest.Exceptions;

public class QuantiteInvalideException : PlantaGestException
{
    public QuantiteInvalideException(string message = "La quantité est invalide (elle doit être strictement positive).")
        : base(message) { }
}

public class DateInvalideException : PlantaGestException
{
    public DateInvalideException(string message = "La date est invalide.")
        : base(message) { }
}
