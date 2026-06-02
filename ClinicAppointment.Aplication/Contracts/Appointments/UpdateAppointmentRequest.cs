using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointment.Aplication.Contracts.Appointments
{
    public sealed class UpdateAppointmentRequest
    {
        public int DoctorId { get; init; }
        public string PatientName { get; init; }
        public DateTime AppointmentDate { get; init; }
        public int DurationMinutes { get; init; }
        public string Status { get; init; }
        public string? Notes { get; init; }
    }
}
