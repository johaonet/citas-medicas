using ClinicAppointment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointment.Infrastructure.Persistence
{
    public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Appointment> Appointments => Set<Appointment>();

        protected override void OnModelCreating(ModelBuilder modelbouilder)
        {
            modelbouilder.Entity<Doctor>(entity =>
            {
                entity.ToTable("Doctors");
                entity.HasKey(doctor => doctor.Id);
                entity.Property(doctor => doctor.Name).HasMaxLength(100).IsRequired();
                entity.Property(doctor => doctor.Specialty).HasMaxLength(100).IsRequired();
                entity.Property(doctor => doctor.CreatedAt).IsRequired();

            });

            modelbouilder.Entity<Appointment>(entity =>
            {
                entity.ToTable("Appointments");
                entity.HasKey(appointment => appointment.Id);
                entity.Property(appointment => appointment.PatientName).HasMaxLength(150).IsRequired();
                entity.Property(appointment => appointment.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
                entity.Property(appointment => appointment.DurationMinutes).IsRequired();
                entity.Property(appointment => appointment.Notes).IsRequired();
                entity.Property(appointment => appointment.AppointmentDate).IsRequired();
                entity.Property(appointment => appointment.CreatedAt).IsRequired();


                entity.HasIndex(appointment => new
                {
                    appointment.DoctorId,
                    appointment.AppointmentDate,
                    appointment.Status,
                });

                entity.HasOne(appointment => appointment.Doctor)
                .WithMany(doctor => doctor.Appointments)
                .HasForeignKey(Appointment => Appointment.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            });
        }
    }
}
