namespace ClinicAppointment.Aplication.Contracts.Appointments
{
    public sealed class AppointmentResponse
    {
        public required int Id { get; init; }
        public required int DoctorId { get; init; }
        public required string DoctorName { get; init; }
        public required string PatientName { get; init; }
        public DateTime AppointmentDate { get; init; }
        public required int DurationMinutes { get; init; }
        public required string Status { get; init; }
        public DateTime CreatedAt { get; init; }



    }
}
