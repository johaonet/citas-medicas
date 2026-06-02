using ClinicAppointment.Aplication.Contracts.Doctors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointment.Aplication.Interfaces
{
    public interface IDoctorService
    {
        Task<DoctorResponse> CreateAsync(CreateDoctorRequest request, CancellationToken cancellationToken);
        Task<DoctorResponse> UpdateAsync(int id, UpdateDoctorRequest request, CancellationToken cancellationToken);
        Task DeleteAsync(int id, CancellationToken cancellationToken);
        Task<DoctorResponse> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<DoctorResponse>> GetAllAsync(CancellationToken cancellationToken);

    }
}
