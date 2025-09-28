using BloodDonationSystem.DTOs;
using BloodDonationSystem.Interfaces;
using BloodDonationSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonationSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class DonationRequestController : ControllerBase
    {
        private readonly IDonationRequestRepository _requestRepository;

        public DonationRequestController(IDonationRequestRepository requestRepository)
        {
            _requestRepository = requestRepository;
        }

        // GET: api/DonationRequest


        [HttpGet]
        public async Task<ActionResult<IEnumerable<DonationRequestDto>>> GetAllRequests()
        {
            try
            {
                var requests = await _requestRepository.GetAllAsync();
                var dtos = requests.Select(MapToDto).ToList();
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/DonationRequest/{id}

        [HttpGet("{id}")]
        public async Task<ActionResult<DonationRequestDto>> GetRequest(int id)
        {
            try
            {
                var request = await _requestRepository.GetByIdAsync(id);
                if (request == null)
                    return NotFound($"Donation request with ID {id} not found");

                return Ok(MapToDto(request));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/DonationRequest/blood-type/{bloodType}
        [HttpGet("blood-type/{bloodType}")]
        public async Task<ActionResult<IEnumerable<DonationRequestDto>>> GetRequestsByBloodType(string bloodType)
        {
            try
            {
                var requests = await _requestRepository.GetByBloodTypeAsync(bloodType);
                var dtos = requests.Select(MapToDto).ToList();
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/DonationRequest/status/{status}
        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<DonationRequestDto>>> GetRequestsByStatus(string status)
        {
            try
            {
                var requests = await _requestRepository.GetByStatusAsync(status);
                var dtos = requests.Select(MapToDto).ToList();
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/DonationRequest/active
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<DonationRequestDto>>> GetActiveRequests()
        {
            try
            {
                var requests = await _requestRepository.GetActiveRequestsAsync();
                var dtos = requests.Select(MapToDto).ToList();
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/DonationRequest/urgent
        [HttpGet("urgent")]
        public async Task<ActionResult<IEnumerable<DonationRequestDto>>> GetUrgentRequests()
        {
            try
            {
                var requests = await _requestRepository.GetUrgentRequestsAsync();
                var dtos = requests.Select(MapToDto).ToList();
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // POST: api/DonationRequest
        
        [HttpPost]
        public async Task<ActionResult<DonationRequest>> CreateRequest(DonationRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var createdRequest = await _requestRepository.AddAsync(request);
                return CreatedAtAction(nameof(GetRequest), new { id = createdRequest.RequestId }, createdRequest);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PUT: api/DonationRequest/{id}

        [HttpPut("{id}")]
        public async Task<ActionResult<DonationRequest>> UpdateRequest(int id, DonationRequest request)
        {
            try
            {
                if (id != request.RequestId)
                    return BadRequest("ID mismatch");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (!await _requestRepository.ExistsAsync(id))
                    return NotFound($"Donation request with ID {id} not found");

                var updatedRequest = await _requestRepository.UpdateAsync(request);
                return Ok(updatedRequest);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // DELETE: api/DonationRequest/{id}

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            try
            {
                var result = await _requestRepository.DeleteAsync(id);
                if (!result)
                    return NotFound($"Donation request with ID {id} not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PATCH: api/DonationRequest/{id}/status
        [HttpPatch("{id}/status")]
        public async Task<ActionResult<DonationRequest>> UpdateRequestStatus(int id, [FromBody] string status)
        {
            try
            {
                var request = await _requestRepository.GetByIdAsync(id);
                if (request == null)
                    return NotFound($"Donation request with ID {id} not found");

                request.Status = status;
                var updatedRequest = await _requestRepository.UpdateAsync(request);
                return Ok(updatedRequest);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Helper method to map entity to DTO
        private static DonationRequestDto MapToDto(DonationRequest request)
        {
            return new DonationRequestDto
            {
                RequestId = request.RequestId,
                PatientName = request.PatientName,
                BloodTypeNeeded = request.BloodTypeNeeded,
                UnitsNeeded = request.UnitsNeeded,
                Status = request.Status,
                RequestDate = request.RequestDate
            };
        }
    }
}
