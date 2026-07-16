namespace Domain.Exceptions;

public class NotFoundException : DomainException
{
    public NotFoundException(string message)
        : base("NOT_FOUND", message) { }

    public NotFoundException(string entityName, object key)
        : base("NOT_FOUND", $"{entityName} con identificador '{key}' no fue encontrado.") { }
}