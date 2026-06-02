using ClinicAppointment.Aplication.Contracts.Appointments;
using ClinicAppointment.Domain.Entities;

namespace ClinicAppointment.Aplication.Interfaces
{
    public interface IAppointmentRepository
    {
        Task AddAsync(Appointment appointment, CancellationToken cancellationToken);
        Task<(IReadOnlyCollection<Appointment> Items, int Total)> SearchAsync(AppointmentQueryParamaters paramenters, CancellationToken cancellationToken);
        Task<Appointment?> GetByIdAsync(int Id, bool asNoTracking, CancellationToken cancellationToken);
        Task DeleteAsync(Appointment appointment, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
        Task<bool> HasOverlapAsync(int doctorId, DateTime appointmentDate, int durationMinutes, int? excludedAppointmentId, CancellationToken cancellationToken);
    }
}
