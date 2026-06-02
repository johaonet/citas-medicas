
namespace ClinicAppointment.Aplication.Exceptions
{
    public sealed class NotFoundException : ApiException
    {
        public NotFoundException(string message) : base(message) { }
    }
}
