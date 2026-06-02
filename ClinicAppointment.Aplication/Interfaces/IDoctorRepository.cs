using ClinicAppointment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointment.Aplication.Interfaces
{
    public interface IDoctorRepository
    {
        Task AddAsync(Doctor doctor, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<Doctor>> GetAllAsync(CancellationToken cancellationToken);
        Task<Doctor?> GetByIdAsync(int id, bool asNoTracking, CancellationToken cancellationToken);
        Task<bool> HasFutureActiveAppointmentAsync(int doctorId, DateTime currentDate, CancellationToken cancellationToken);
        Task DeleteAsync(Doctor doctor, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
