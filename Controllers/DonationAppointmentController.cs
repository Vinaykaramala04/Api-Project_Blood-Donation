using BloodDonationSystem.DTOs;
using BloodDonationSystem.Interfaces;
using BloodDonationSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonationSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
   
    public class DonationAppointmentController : ControllerBase
    {
        private readonly IDonationAppointmentRepository _appointmentRepository;

        public DonationAppointmentController(IDonationAppointmentRepository appointmentRepository)
        {
            _appointmentRepository = appointmentRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DonationAppointment>>> GetAllAppointments()
        {
            try
            {
                var appointments = await _appointmentRepository.GetAllAsync();
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


     
        [HttpGet("{id}")]
        public async Task<ActionResult<DonationAppointment>> GetAppointment(int id)
        {
            try
            {
                var appointment = await _appointmentRepository.GetByIdAsync(id);
                if (appointment == null)
                    return NotFound($"Appointment with ID {id} not found");

                return Ok(appointment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpGet("donor/{donorId}")]
        public async Task<ActionResult<IEnumerable<DonationAppointment>>> GetAppointmentsByDonor(int donorId)
        {
            try
            {
                var appointments = await _appointmentRepository.GetByDonorIdAsync(donorId);
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        
        [HttpGet("center/{centerId}")]
        public async Task<ActionResult<IEnumerable<DonationAppointment>>> GetAppointmentsByCenter(int centerId)
        {
            try
            {
                var appointments = await _appointmentRepository.GetByCenterIdAsync(centerId);
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<DonationAppointment>>> GetAppointmentsByStatus(string status)
        {
            try
            {
                var appointments = await _appointmentRepository.GetByStatusAsync(status);
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("date-range")]
        public async Task<ActionResult<IEnumerable<DonationAppointment>>> GetAppointmentsByDateRange(
            [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var appointments = await _appointmentRepository.GetByDateRangeAsync(startDate, endDate);
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<DonationAppointment>> CreateAppointment([FromBody] CreateDonationAppointmentDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Check for conflicting appointments
                var hasConflict = await _appointmentRepository.HasConflictingAppointmentAsync(
                    dto.DonorId, dto.AppointmentDate);

                if (hasConflict)
                    return Conflict("Donor has a conflicting appointment within 4 hours of this time");

                var appointment = new DonationAppointment
                {
                    AppointmentDate = dto.AppointmentDate,
                    Status = dto.Status,
                    DonorId = dto.DonorId,
                    CenterId = dto.CenterId
                };

                var createdAppointment = await _appointmentRepository.AddAsync(appointment);

                return CreatedAtAction(nameof(GetAppointment),
                    new { id = createdAppointment.AppointmentId },
                    createdAppointment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<DonationAppointment>> UpdateAppointment(int id, DonationAppointment appointment)
        {
            try
            {
                if (id != appointment.AppointmentId)
                    return BadRequest("ID mismatch");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (!await _appointmentRepository.ExistsAsync(id))
                    return NotFound($"Appointment with ID {id} not found");

                var updatedAppointment = await _appointmentRepository.UpdateAsync(appointment);
                return Ok(updatedAppointment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            try
            {
                var result = await _appointmentRepository.DeleteAsync(id);
                if (!result)
                    return NotFound($"Appointment with ID {id} not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPatch("{id}/status")]
        public async Task<ActionResult<DonationAppointment>> UpdateAppointmentStatus(int id, [FromBody] string status)
        {
            try
            {
                var appointment = await _appointmentRepository.GetByIdAsync(id);
                if (appointment == null)
                    return NotFound($"Appointment with ID {id} not found");

                appointment.Status = status;
                var updatedAppointment = await _appointmentRepository.UpdateAsync(appointment);
                return Ok(updatedAppointment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("check-conflict")]
        public async Task<ActionResult<bool>> CheckAppointmentConflict(
            [FromQuery] int donorId, [FromQuery] DateTime appointmentDate)
        {
            try
            {
                var hasConflict = await _appointmentRepository.HasConflictingAppointmentAsync(donorId, appointmentDate);
                return Ok(hasConflict);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}