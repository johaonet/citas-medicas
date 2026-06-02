
namespace ClinicAppointment.Aplication.Contracts.Appointments
{
    public sealed class AppointmentQueryParamaters
    {
        public int? DoctorId { get; init; }
        public string? Status { get; init; }
        public string? PatientName { get; init; }
        public DateTime? AppointmentDateFrom { get; init; }
        public DateTime? AppointmentDateTo { get; init; }
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SortBy { get; init; }
        public string? SortOrder { get; init; }


    }
}
