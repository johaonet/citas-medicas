namespace ClinicAppointments.Api.Middleware
{
    public sealed class ErrorResponse
    {
        public required int StatusCode {  get; init; }
        public required string Message {  get; init; }
        public string? TraceId {  get; init; }
        public IDictionary<string, string[]>? Errors {  get; init; }
    }
}
