namespace Domain.Exceptions;

public class DomainValidationException : DomainException
{
    public IDictionary<string, string[]> Errors { get; }

    public DomainValidationException(string message)
        : base("VALIDATION_ERROR", message)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public DomainValidationException(IDictionary<string, string[]> errors)
        : base("VALIDATION_ERROR", "Se encontraron uno o más errores de validación.")
    {
        Errors = errors;
    }
}