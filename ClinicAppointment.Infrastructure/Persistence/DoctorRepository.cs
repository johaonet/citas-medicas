using ClinicAppointment.Aplication.Interfaces;
using ClinicAppointment.Domain.Entities;
using ClinicAppointment.Domain.Enum;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointment.Infrastructure.Persistence
{
    public sealed class DoctorRepository(AppDbContext dbContext) : IDoctorRepository
    {
        Task IDoctorRepository.AddAsync(Doctor doctor, CancellationToken cancellationToken)
        {
            return dbContext.Doctors.AddAsync(doctor, cancellationToken).AsTask();
        }

        Task IDoctorRepository.DeleteAsync(Doctor doctor, CancellationToken cancellationToken)
        {
            dbContext.Doctors.Remove(doctor);
            return Task.CompletedTask;

        }

        async Task<IReadOnlyCollection<Doctor>> IDoctorRepository.GetAllAsync(CancellationToken cancellationToken)
        {
            return await dbContext.Doctors.AsNoTracking()
                .OrderBy(Doctor => Doctor.Name)
                .ToListAsync(cancellationToken);
        }

        Task<Doctor?> IDoctorRepository.GetByIdAsync(int id, bool asNoTracking, CancellationToken cancellationToken)
        {
            var query = asNoTracking ? dbContext.Doctors.AsNoTracking() : dbContext.Doctors;
            return query.FirstOrDefaultAsync(doctor => doctor.Id == id, cancellationToken);
        }

        Task<bool> IDoctorRepository.HasFutureActiveAppointmentAsync(int doctorId, DateTime currentDate, CancellationToken cancellationToken)
        {
            return dbContext.Appointments.AnyAsync(
                appointment =>
                appointment.Id == doctorId &&
                appointment.AppointmentDate > currentDate &&
                appointment.Status != AppointmentStatus.Cancelled,
                cancellationToken
                );
        }

        Task IDoctorRepository.SaveChangesAsync(CancellationToken cancellationToken)
        {
            return dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
