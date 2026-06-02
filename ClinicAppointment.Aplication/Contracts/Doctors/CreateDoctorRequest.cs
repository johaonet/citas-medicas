using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointment.Aplication.Contracts.Doctors
{
    public sealed class CreateDoctorRequest
    {
        public string Name { get; set; }
        public string Specialty { get; init; }
        public bool IsActive { get; set; } = true;

    }
}
