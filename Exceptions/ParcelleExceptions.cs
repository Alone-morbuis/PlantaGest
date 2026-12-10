namespace PlantaGest.Exceptions;

public class SuperficieInvalideException : PlantaGestException
{
    public SuperficieInvalideException(string message = "La superficie est invalide.")
        : base(message) { }
}
