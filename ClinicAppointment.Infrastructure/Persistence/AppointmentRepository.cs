using ClinicAppointment.Aplication.Contracts.Appointments;
using ClinicAppointment.Aplication.Interfaces;
using ClinicAppointment.Domain.Entities;
using ClinicAppointment.Domain.Enum;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointment.Infrastructure.Persistence
{
    public class AppointmentRepository(AppDbContext dbContext) : IAppointmentRepository
    {
        public Task AddAsync(Appointment appointment, CancellationToken cancellationToken)
        {
            return dbContext.Appointments.AddAsync(appointment, cancellationToken).AsTask();

        }

        public Task DeleteAsync(Appointment appointment, CancellationToken cancellationToken)
        {
            dbContext.Appointments.Remove(appointment);
            return Task.CompletedTask;
        }

        public Task<Appointment?> GetByIdAsync(int Id, bool asNoTracking, CancellationToken cancellationToken)
        {
            var query = asNoTracking ? dbContext.Appointments.AsNoTracking() : dbContext.Appointments;
            return query.FirstOrDefaultAsync(doctor => doctor.Id == Id, cancellationToken);
        }

        public Task<bool> HasOverlapAsync(int doctorId, DateTime appointmentDate, int durationMinutes, int? excludedAppointmentId, CancellationToken cancellationToken)
        {
            var newAppointmentEnd = appointmentDate.AddMinutes(durationMinutes);

            return dbContext.Appointments.AsNoTracking()
                .AnyAsync(existing =>
                existing.DoctorId == doctorId &&
                existing.Id != excludedAppointmentId &&
                existing.Status != AppointmentStatus.Cancelled &&
                appointmentDate < existing.AppointmentDate.AddMinutes(existing.DurationMinutes) &&
                newAppointmentEnd > existing.AppointmentDate
                );
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            return dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<(IReadOnlyCollection<Appointment> Items, int Total)> SearchAsync(
                AppointmentQueryParamaters parameters,
                CancellationToken cancellationToken)
        {
            var query = dbContext.Appointments
                .AsNoTracking()
                .Include(appointment => appointment.Doctor)
                .AsQueryable();

            if (parameters.DoctorId.HasValue)
            {
                query = query.Where(appointment => appointment.DoctorId == parameters.DoctorId.Value);
            }

            if (!string.IsNullOrWhiteSpace(parameters.Status) &&
                Enum.TryParse<AppointmentStatus>(parameters.Status, true, out var status))
            {
                query = query.Where(appointment => appointment.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(parameters.PatientName))
            {
                var patientName = parameters.PatientName.Trim().ToLowerInvariant();
                query = query.Where(appointment => appointment.PatientName.ToLower().Contains(patientName));
            }

            if (parameters.AppointmentDateFrom.HasValue)
            {
                query = query.Where(appointment => appointment.AppointmentDate >= parameters.AppointmentDateFrom.Value);
            }

            if (parameters.AppointmentDateTo.HasValue)
            {
                query = query.Where(appointment => appointment.AppointmentDate <= parameters.AppointmentDateTo.Value);
            }

            query = ApplySorting(query, parameters.SortBy, parameters.SortOrder);

            var total = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return (items, total);
        }

        private static IQueryable<Appointment> ApplySorting(
            IQueryable<Appointment> query, 
            string sortBy, 
            string sortOrder 
            )
        {
            var descending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);

            return sortBy?.Trim().ToLowerInvariant() switch
            {
                "appointmentdate" => descending
                    ? query.OrderByDescending(appointment => appointment.AppointmentDate)
                    : query.OrderBy(appointment => appointment.AppointmentDate),
                "createdat" => descending
                    ? query.OrderByDescending(appointment => appointment.CreatedAt)
                    : query.OrderBy(appointment => appointment.CreatedAt),
                _ => query.OrderBy(appointment => appointment.AppointmentDate)

            };
        }
    }
}
