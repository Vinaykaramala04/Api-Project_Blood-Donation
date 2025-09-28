using Microsoft.AspNetCore.Mvc;
using BloodDonationSystem.Interfaces;
using BloodDonationSystem.Models;

namespace BloodDonationSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DonorController : ControllerBase
    {
        private readonly IDonorRepository _donorRepository;

        public DonorController(IDonorRepository donorRepository)
        {
            _donorRepository = donorRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Donor>>> GetAllDonors()
        {
            try
            {
                var donors = await _donorRepository.GetAllAsync();
                return Ok(donors);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Donor>> GetDonor(int id)
        {
            try
            {
                var donor = await _donorRepository.GetByIdAsync(id);
                if (donor == null)
                    return NotFound($"Donor with ID {id} not found");
                
                return Ok(donor);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<Donor>> GetDonorByUserId(int userId)
        {
            try
            {
                var donor = await _donorRepository.GetByUserIdAsync(userId);
                if (donor == null)
                    return NotFound($"Donor with User ID {userId} not found");
                
                return Ok(donor);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("blood-type/{bloodType}")]
        public async Task<ActionResult<IEnumerable<Donor>>> GetDonorsByBloodType(string bloodType)
        {
            try
            {
                var donors = await _donorRepository.GetByBloodTypeAsync(bloodType);
                return Ok(donors);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("eligible")]
        public async Task<ActionResult<IEnumerable<Donor>>> GetEligibleDonors()
        {
            try
            {
                var donors = await _donorRepository.GetEligibleDonorsAsync();
                return Ok(donors);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("recent-donations")]
        public async Task<ActionResult<IEnumerable<Donor>>> GetDonorsByLastDonation([FromQuery] DateTime fromDate)
        {
            try
            {
                var donors = await _donorRepository.GetDonorsByLastDonationDateAsync(fromDate);
                return Ok(donors);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<Donor>> CreateDonor(Donor donor)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var createdDonor = await _donorRepository.AddAsync(donor);
                return CreatedAtAction(nameof(GetDonor), new { id = createdDonor.DonorId }, createdDonor);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Donor>> UpdateDonor(int id, Donor donor)
        {
            try
            {
                if (id != donor.DonorId)
                    return BadRequest("ID mismatch");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (!await _donorRepository.ExistsAsync(id))
                    return NotFound($"Donor with ID {id} not found");

                var updatedDonor = await _donorRepository.UpdateAsync(donor);
                return Ok(updatedDonor);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDonor(int id)
        {
            try
            {
                var result = await _donorRepository.DeleteAsync(id);
                if (!result)
                    return NotFound($"Donor with ID {id} not found");
                
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}