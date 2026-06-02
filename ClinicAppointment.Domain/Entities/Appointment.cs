using ClinicAppointment.Domain.Enum;

namespace ClinicAppointment.Domain.Entities
{
    public sealed class Appointment
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public int DurationMinutes { get; set; }
        public AppointmentStatus Status { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }

        public Doctor? Doctor { get; set; }

    }
}
