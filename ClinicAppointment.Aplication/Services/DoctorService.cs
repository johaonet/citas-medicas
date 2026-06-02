using ClinicAppointment.Aplication.Contracts.Doctors;
using ClinicAppointment.Aplication.Exceptions;
using ClinicAppointment.Aplication.Interfaces;
using ClinicAppointment.Aplication.Mapping;
using ClinicAppointment.Domain.Entities;

namespace ClinicAppointment.Aplication.Services
{
    public sealed class DoctorService(IDoctorRepository doctorRepository,
        IDateTimeProvider dateTimeProvider) : IDoctorService
    {
        public async Task<DoctorResponse> CreateAsync(CreateDoctorRequest request, CancellationToken cancellationToken)
        {
            Validate(request.Name, request.Specialty);

            var doctor = new Doctor
            { 
                Name = request.Name,
                Specialty = request.Specialty,
                CreatedAt = dateTimeProvider.UtcNow,
                IsActive = request.IsActive,
            };

            await doctorRepository.AddAsync(doctor, cancellationToken);
            await doctorRepository.SaveChangesAsync(cancellationToken);

            return doctor.ToResponse();
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var doctor = await doctorRepository.GetByIdAsync(id,asNoTracking: true, cancellationToken) ?? throw new NotFoundException($"Doctor with Id {id} does not exist");

            var hasFutureActiveAppointment = await doctorRepository.HasFutureActiveAppointmentAsync(id, dateTimeProvider.UtcNow, cancellationToken);

            if (hasFutureActiveAppointment) {
                throw new ConflictException("The doctor cannot be deleted because there are future active appointmernts");

            }

            await doctorRepository.DeleteAsync(doctor, cancellationToken);
            await doctorRepository.SaveChangesAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<DoctorResponse>> GetAllAsync(CancellationToken cancellationToken)
        {
            var doctors = await doctorRepository.GetAllAsync(cancellationToken).ConfigureAwait(false);
            return doctors.Select(doctor => doctor.ToResponse()).ToArray();
        }

        public async Task<DoctorResponse> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var doctor = await doctorRepository.GetByIdAsync(id, asNoTracking: true, cancellationToken) ?? throw new NotFoundException($"Doctor with Id {id} does not exist");
            return doctor.ToResponse();
        }

        public async Task<DoctorResponse> UpdateAsync(int id, UpdateDoctorRequest request, CancellationToken cancellationToken)
        {
            Validate(request.Name, request.Specialty);

            var doctor = await doctorRepository.GetByIdAsync(id, asNoTracking: true, cancellationToken) ?? throw new NotFoundException($"Doctor with Id {id} does not exist");

            doctor.Name = request.Name;
            doctor.Specialty = request.Specialty;
            doctor.IsActive = request.IsActive;

            await doctorRepository.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            return doctor.ToResponse();
        }

        private static void Validate(string? name, string? specialty)
        {
            var errors = new Dictionary<string, string[]>();

            if (string.IsNullOrWhiteSpace(name))
            {
                errors["name"] = ["Name is required"];
            }
            else if ( name.Trim().Length > 100)
            {
                errors["name"] = ["Name must not exceed 100 characteres"];
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                errors["specialty"] = ["specialty is required"];
            }


            if (errors.Count > 0)
            {
                throw new RequestValidationException(errors);
            }
        }
    }
}
