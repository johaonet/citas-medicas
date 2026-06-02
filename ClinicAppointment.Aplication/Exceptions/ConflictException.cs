namespace ClinicAppointment.Aplication.Exceptions
{
    public sealed class ConflictException : ApiException
    {
        public ConflictException(string message) : base(message) { }
    }
}
