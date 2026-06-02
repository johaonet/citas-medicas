using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointment.Aplication.Exceptions
{
    public sealed class RequestValidationException : ApiException
    {
        public RequestValidationException(IDictionary<string, string[]> errors) : base("One or more validation errors has occurred")
        {
            Errors = errors;
        }

        public IDictionary<string, string[]> Errors { get; }
    }
}
