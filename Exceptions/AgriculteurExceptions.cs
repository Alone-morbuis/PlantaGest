namespace PlantaGest.Exceptions;

public class AgriculteurDejaExistantException : PlantaGestException
{
    public AgriculteurDejaExistantException(string message = "Un profil d'agriculteur existe déjà.")
        : base(message) { }
}
