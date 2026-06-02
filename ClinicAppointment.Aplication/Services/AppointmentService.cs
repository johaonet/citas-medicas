using ClinicAppointment.Aplication.Contracts.Appointments;
using ClinicAppointment.Aplication.Contracts.Common;
using ClinicAppointment.Aplication.Exceptions;
using ClinicAppointment.Aplication.Interfaces;
using ClinicAppointment.Aplication.Mapping;
using ClinicAppointment.Domain.Entities;
using ClinicAppointment.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointment.Aplication.Services
{

    public sealed class AppointmentService(
        IAppointmentRepository appointmentRepository,
        IDoctorRepository doctorRepository,
        IDateTimeProvider dateTimeProvider) : IAppointmentService
    {
        public async Task<AppointmentResponse> CreateAsync(CreateAppointmentRequest request, CancellationToken cancellationToken)
        {
            var status = ParseStatus(request.Status, "status", defaultValue: AppointmentStatus.Scheduled);
            await ValidateAppointmentRequestAsync(
                request.DoctorId,
                request.PatientName,
                request.AppointmentDate,
                request.DurationMinutes,
                status,
                null,
                cancellationToken);

            var appointment = new Appointment
            {
                DoctorId = request.DoctorId,
                PatientName = request.PatientName!.Trim(),
                AppointmentDate = request.AppointmentDate,
                DurationMinutes = request.DurationMinutes,
                Status = status,
                Notes = NormalizeNotes(request.Notes),
                CreatedAt = dateTimeProvider.UtcNow
            };

            await appointmentRepository.AddAsync(appointment, cancellationToken);
            await appointmentRepository.SaveChangesAsync(cancellationToken);

            var createdAppointment = await appointmentRepository.GetByIdAsync(appointment.Id, asNoTracking: true, cancellationToken)
                ?? throw new NotFoundException($"Appointment with id {appointment.Id} was not found.");

            return createdAppointment.ToResponse();
        }
        public async Task<PagedResponse<AppointmentResponse>> GetAllAsync(AppointmentQueryParamaters parameters, CancellationToken cancellationToken)
        {
            ValidateQueryParameters(parameters);

            if (!string.IsNullOrWhiteSpace(parameters.Status))
            {
                ParseStatus(parameters.Status, "status");
            }

            var (items, total) = await appointmentRepository.SearchAsync(parameters, cancellationToken);

            return new PagedResponse<AppointmentResponse>
            {
                Data = items.Select(appointment => appointment.ToResponse()).ToArray(),
                Total = total,
                Page = parameters.Page,
                PageSize = parameters.PageSize
            };
        }

        public async Task<AppointmentResponse> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var appointment = await appointmentRepository.GetByIdAsync(id, asNoTracking: true, cancellationToken)
                ?? throw new NotFoundException($"Appointment with id {id} was not found.");

            return appointment.ToResponse();
        }

        public async Task<AppointmentResponse> UpdateAsync(int id, UpdateAppointmentRequest request, CancellationToken cancellationToken)
        {
            var existingAppointment = await appointmentRepository.GetByIdAsync(id, asNoTracking: false, cancellationToken)
                ?? throw new NotFoundException($"Appointment with id {id} was not found.");

            if (existingAppointment.Status == AppointmentStatus.Completed)
            {
                throw new ConflictException("A completed appointment cannot be modified.");
            }

            var status = ParseStatus(request.Status, "status", defaultValue: existingAppointment.Status);
            await ValidateAppointmentRequestAsync(
                request.DoctorId,
                request.PatientName,
                request.AppointmentDate,
                request.DurationMinutes,
                status,
                existingAppointment.Id,
                cancellationToken);

            existingAppointment.DoctorId = request.DoctorId;
            existingAppointment.PatientName = request.PatientName!.Trim();
            existingAppointment.AppointmentDate = request.AppointmentDate;
            existingAppointment.DurationMinutes = request.DurationMinutes;
            existingAppointment.Status = status;
            existingAppointment.Notes = NormalizeNotes(request.Notes);

            await appointmentRepository.SaveChangesAsync(cancellationToken);

            var updatedAppointment = await appointmentRepository.GetByIdAsync(id, asNoTracking: true, cancellationToken)
                ?? throw new NotFoundException($"Appointment with id {id} was not found.");

            return updatedAppointment.ToResponse();
        }

        public async Task<AppointmentResponse> CancelAsync(int id, CancellationToken cancellationToken)
        {
            var appointment = await appointmentRepository.GetByIdAsync(id, asNoTracking: false, cancellationToken)
                ?? throw new NotFoundException($"Appointment with id {id} was not found.");

            if (appointment.Status == AppointmentStatus.Completed)
            {
                throw new ConflictException("A completed appointment cannot be cancelled.");
            }

            appointment.Status = AppointmentStatus.Cancelled;
            await appointmentRepository.SaveChangesAsync(cancellationToken);

            var cancelledAppointment = await appointmentRepository.GetByIdAsync(id, asNoTracking: true, cancellationToken)
                ?? throw new NotFoundException($"Appointment with id {id} was not found.");

            return cancelledAppointment.ToResponse();
        }

        private async Task ValidateAppointmentRequestAsync(
            int doctorId,
            string? patientName,
            DateTime appointmentDate,
            int durationMinutes,
            AppointmentStatus status,
            int? appointmentId,
            CancellationToken cancellationToken)
        {
            var errors = new Dictionary<string, string[]>();

            if (doctorId <= 0)
            {
                errors["doctorId"] = ["DoctorId must be greater than 0."];
            }

            if (string.IsNullOrWhiteSpace(patientName))
            {
                errors["patientName"] = ["PatientName is required."];
            }

            if (appointmentDate <= dateTimeProvider.UtcNow)
            {
                errors["appointmentDate"] = ["AppointmentDate must be greater than the current date and time."];
            }

            if (durationMinutes <= 0)
            {
                errors["durationMinutes"] = ["DurationMinutes must be greater than 0."];
            }

            if (errors.Count > 0)
            {
                throw new RequestValidationException(errors);
            }

            var doctor = await doctorRepository.GetByIdAsync(doctorId, asNoTracking: true, cancellationToken)
                ?? throw new NotFoundException($"Doctor with id {doctorId} was not found.");

            if (!doctor.IsActive)
            {
                throw new ConflictException("Appointments cannot be scheduled with an inactive doctor.");
            }

            if (status != AppointmentStatus.Cancelled)
            {
                var hasOverlap = await appointmentRepository.HasOverlapAsync(
                    doctorId,
                    appointmentDate,
                    durationMinutes,
                    appointmentId,
                    cancellationToken);

                if (hasOverlap)
                {
                    throw new ConflictException("The appointment overlaps with another active appointment for the same doctor.");
                }
            }
        }

        private static AppointmentStatus ParseStatus(string? statusValue, string fieldName, AppointmentStatus? defaultValue = null)
        {
            if (string.IsNullOrWhiteSpace(statusValue))
            {
                if (defaultValue.HasValue)
                {
                    return defaultValue.Value;
                }

                throw new RequestValidationException(new Dictionary<string, string[]>
                {
                    [fieldName] = ["Status is required."]
                });
            }

            if (Enum.TryParse<AppointmentStatus>(statusValue, true, out var status))
            {
                return status;
            }

            throw new RequestValidationException(new Dictionary<string, string[]>
            {
                [fieldName] = ["Status must be Scheduled, Completed or Cancelled."]
            });
        }

        private static void ValidateQueryParameters(AppointmentQueryParamaters parameters)
        {
            var errors = new Dictionary<string, string[]>();

            if (parameters.Page <= 0)
            {
                errors["page"] = ["Page must be greater than 0."];
            }

            if (parameters.PageSize <= 0 || parameters.PageSize > 50)
            {
                errors["pageSize"] = ["PageSize must be between 1 and 50."];
            }

            if (parameters.AppointmentDateFrom.HasValue &&
                parameters.AppointmentDateTo.HasValue &&
                parameters.AppointmentDateFrom > parameters.AppointmentDateTo)
            {
                errors["appointmentDateRange"] = ["AppointmentDateFrom must be less than or equal to AppointmentDateTo."];
            }

            if (!string.IsNullOrWhiteSpace(parameters.SortBy) &&
                !string.Equals(parameters.SortBy, "appointmentDate", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(parameters.SortBy, "createdAt", StringComparison.OrdinalIgnoreCase))
            {
                errors["sortBy"] = ["SortBy must be appointmentDate or createdAt."];
            }

            if (!string.IsNullOrWhiteSpace(parameters.SortOrder) &&
                !string.Equals(parameters.SortOrder, "asc", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(parameters.SortOrder, "desc", StringComparison.OrdinalIgnoreCase))
            {
                errors["sortOrder"] = ["SortOrder must be asc or desc."];
            }

            if (errors.Count > 0)
            {
                throw new RequestValidationException(errors);
            }
        }

        private static string? NormalizeNotes(string? notes) =>
            string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();

        
    }

}
