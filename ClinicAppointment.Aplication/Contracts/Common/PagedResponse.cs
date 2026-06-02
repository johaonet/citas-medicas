using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointment.Aplication.Contracts.Common
{
    public sealed class PagedResponse<T>
    {
        public required int Total { get; init; }
        public required int Page { get; init; }
        public required int PageSize { get; init; }
        public required IReadOnlyCollection<T> Data { get; init; }
    }
}
