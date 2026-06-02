using ClinicAppointment.Aplication.Contracts.Appointments;
using ClinicAppointment.Aplication.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointments.Api.Controllers
{
    [ApiController]
    [Route("api/appointments")]
    public class AppointmentsController(IAppointmentService appointmentService) : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(AppointmentResponse), StatusCodes.Status201Created)]
        public async Task<ActionResult<AppointmentResponse>> Create(
                    [FromBody] CreateAppointmentRequest request,
                    CancellationToken cancellationToken
                    )
        {
            var response = await appointmentService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(AppointmentResponse), StatusCodes.Status201Created)]
        public async Task<ActionResult<AppointmentResponse>> GetById(
         int id,
        CancellationToken cancellationToken
        )
        {
            var response = await appointmentService.GetByIdAsync(id, cancellationToken);
            return Ok(response);
        }

        [HttpGet()]
        [ProducesResponseType(typeof(AppointmentResponse), StatusCodes.Status201Created)]
        public async Task<ActionResult<AppointmentResponse>> GetAll(
            [FromQuery] AppointmentQueryParamaters paramaters,
        CancellationToken cancellationToken
        )
        {
            var response = await appointmentService.GetAllAsync(paramaters, cancellationToken);
            return Ok(response);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(AppointmentResponse), StatusCodes.Status201Created)]
        public async Task<ActionResult<AppointmentResponse>> Update(
            int id,
         [FromBody] UpdateAppointmentRequest request,
        CancellationToken cancellationToken
        )
        {
            var response = await appointmentService.UpdateAsync(id, request, cancellationToken);
            return Ok(response);
        }

        [HttpPatch("{id:int}/cancel")]
        [ProducesResponseType(typeof(AppointmentResponse), StatusCodes.Status201Created)]
        public async Task<ActionResult<AppointmentResponse>> Cancel(
            int id,
        CancellationToken cancellationToken
        )
        {
            var response = await appointmentService.CancelAsync(id, cancellationToken);
            return Ok(response);
        }
    }
}
