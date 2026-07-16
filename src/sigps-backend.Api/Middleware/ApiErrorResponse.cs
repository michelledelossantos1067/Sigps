namespace Api.Middlewares;

public class ApiErrorResponse
{
    public string Code { get; set; } = default!;
    public string Message { get; set; } = default!;
    public IDictionary<string, string[]>? Details { get; set; }
    public string? TraceId { get; set; }
}