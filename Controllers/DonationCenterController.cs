using BloodDonationSystem.DTOs;
using BloodDonationSystem.Interfaces;
using BloodDonationSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonationSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class DonationCenterController : ControllerBase
    {
        private readonly IDonationCenterRepository _centerRepository;

        public DonationCenterController(IDonationCenterRepository centerRepository)
        {
            _centerRepository = centerRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DonationCenter>>> GetAllCenters()
        {
            try
            {
                var centers = await _centerRepository.GetAllAsync();
                return Ok(centers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<DonationCenter>> GetCenter(int id)
        {
            try
            {
                var center = await _centerRepository.GetByIdAsync(id);
                if (center == null)
                    return NotFound($"Donation center with ID {id} not found");

                return Ok(center);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<DonationCenter>>> GetActiveCenters()
        {
            try
            {
                var centers = await _centerRepository.GetActiveCentersAsync();
                return Ok(centers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("name/{centerName}")]
        public async Task<ActionResult<DonationCenter>> GetCenterByName(string centerName)
        {
            try
            {
                var center = await _centerRepository.GetByNameAsync(centerName);
                if (center == null)
                    return NotFound($"Donation center with name '{centerName}' not found");

                return Ok(center);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<DonationCenter>> CreateCenter([FromBody] CreateDonationCenterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var center = new DonationCenter
            {
                CenterName = dto.CenterName,
                Address = dto.Address,
                Phone = dto.Phone,
                IsActive = dto.IsActive
            };

            var createdCenter = await _centerRepository.AddAsync(center);

            return CreatedAtAction(nameof(GetCenter), new { id = createdCenter.CenterId }, createdCenter);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<DonationCenter>> UpdateCenter(int id, DonationCenter center)
        {
            try
            {
                if (id != center.CenterId)
                    return BadRequest("ID mismatch");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (!await _centerRepository.ExistsAsync(id))
                    return NotFound($"Donation center with ID {id} not found");

                var updatedCenter = await _centerRepository.UpdateAsync(center);
                return Ok(updatedCenter);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCenter(int id)
        {
            try
            {
                var result = await _centerRepository.DeleteAsync(id);
                if (!result)
                    return NotFound($"Donation center with ID {id} not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpPatch("{id}/deactivate")]
        public async Task<ActionResult<DonationCenter>> DeactivateCenter(int id)
        {
            try
            {
                var center = await _centerRepository.GetByIdAsync(id);
                if (center == null)
                    return NotFound($"Donation center with ID {id} not found");

                center.IsActive = false;
                var updatedCenter = await _centerRepository.UpdateAsync(center);
                return Ok(updatedCenter);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPatch("{id}/activate")]
        public async Task<ActionResult<DonationCenter>> ActivateCenter(int id)
        {
            try
            {
                var center = await _centerRepository.GetByIdAsync(id);
                if (center == null)
                    return NotFound($"Donation center with ID {id} not found");

                center.IsActive = true;
                var updatedCenter = await _centerRepository.UpdateAsync(center);
                return Ok(updatedCenter);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}