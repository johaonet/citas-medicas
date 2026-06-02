using ClinicAppointment.Aplication.Contracts.Appointments;
using ClinicAppointment.Aplication.Contracts.Common;

namespace ClinicAppointment.Aplication.Interfaces
{
    public interface IAppointmentService
    {
        Task<AppointmentResponse> CreateAsync(CreateAppointmentRequest request, CancellationToken cancellationToken);
        Task<AppointmentResponse> UpdateAsync(int id, UpdateAppointmentRequest request, CancellationToken cancellationToken);
        Task<AppointmentResponse> CancelAsync(int id, CancellationToken cancellationToken);
        Task<AppointmentResponse> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<PagedResponse<AppointmentResponse>> GetAllAsync(AppointmentQueryParamaters appointmentQueryParamaters, CancellationToken cancellationToken);
    }
}
