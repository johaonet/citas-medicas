using ClinicAppointment.Aplication.Interfaces;
using ClinicAppointment.Aplication.Services;
using ClinicAppointment.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using ClinicAppointment.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointment.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IDoctorRepository, DoctorRepository>();
            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            services.AddScoped<IDoctorService, DoctorService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();

            return services;
        }
    }
}
