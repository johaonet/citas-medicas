namespace ClinicAppointment.Aplication.Contracts.Doctors
{
    public sealed class DoctorResponse
    {
        public required int Id { get; init; }
        public required string Name { get; init; }
        public string Specialty { get; init; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }

    }
}
