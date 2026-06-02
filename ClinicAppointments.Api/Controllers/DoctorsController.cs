using ClinicAppointment.Aplication.Contracts.Doctors;
using ClinicAppointment.Aplication.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointments.Api.Controllers
{
    [ApiController]
    [Route("api/doctors")]
    public class DoctorsController(IDoctorService doctorService) : ControllerBase
    {

        [HttpPost]
        [ProducesResponseType(typeof(DoctorResponse), StatusCodes.Status201Created)]
        public async Task<ActionResult<DoctorResponse>> Create(
            [FromBody] CreateDoctorRequest request,
            CancellationToken cancellationToken
            )
        {
            var response = await doctorService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(DoctorResponse), StatusCodes.Status201Created)]
        public async Task<ActionResult<DoctorResponse>> GetById(
         int id,
        CancellationToken cancellationToken
        )
        {
            var response = await doctorService.GetByIdAsync(id, cancellationToken);
            return Ok(response);
        }

        [HttpGet]
        [ProducesResponseType(typeof(DoctorResponse), StatusCodes.Status201Created)]
        public async Task<ActionResult<IReadOnlyCollection<DoctorResponse>>> GetAll(
        CancellationToken cancellationToken
        )
        {
            var response = await doctorService.GetAllAsync(cancellationToken);
            return Ok(response);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(DoctorResponse), StatusCodes.Status201Created)]
        public async Task<ActionResult<DoctorResponse>> Update(
            int id,
         [FromBody] UpdateDoctorRequest request,
        CancellationToken cancellationToken
        )
        {
            var response = await doctorService.UpdateAsync(id, request, cancellationToken);
            return Ok(response);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(DoctorResponse), StatusCodes.Status201Created)]
        public async Task<ActionResult<DoctorResponse>> Delete(
        int id,
        CancellationToken cancellationToken
        )
        {
             await doctorService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
