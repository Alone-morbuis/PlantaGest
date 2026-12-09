namespace PlantaGest.Exceptions;

public class BailleurRequisException : PlantaGestException
{
    public BailleurRequisException(string message = "Une parcelle louée doit avoir un bailleur.")
        : base(message) { }
}
