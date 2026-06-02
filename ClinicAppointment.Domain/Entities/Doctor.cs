

namespace ClinicAppointment.Domain.Entities
{
    public sealed class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Specialty { get; set; } 
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public ICollection<Appointment> Appointments { get; set; } = [];
    }
}
