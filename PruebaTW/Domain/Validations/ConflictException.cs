namespace PruebaTW.Domain.Validations;

public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}