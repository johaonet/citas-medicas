using ClinicAppointment.Aplication.Contracts.Appointments;
using ClinicAppointment.Aplication.Contracts.Doctors;
using ClinicAppointment.Domain.Entities;

namespace ClinicAppointment.Aplication.Mapping
{
    public static class MappingExtensions
    {
        public static DoctorResponse ToResponse(this Doctor doctor)
        {
            return new DoctorResponse
            {
                Id = doctor.Id,
                Name = doctor.Name,
                CreatedAt = doctor.CreatedAt,
                IsActive = doctor.IsActive,
                Specialty = doctor.Specialty
            };
        }

        public static AppointmentResponse ToResponse(this Appointment appointment)
        {
            return new AppointmentResponse
            {
                Id = appointment.Id,
                DoctorId = appointment.DoctorId,
                DoctorName = appointment.Doctor?.Name ?? string.Empty,
                CreatedAt = appointment.CreatedAt,
                DurationMinutes = appointment.DurationMinutes,
                AppointmentDate = appointment.AppointmentDate,
                PatientName = appointment.PatientName,
                Status = appointment.Status.ToString()
            };

        }

    }
}
