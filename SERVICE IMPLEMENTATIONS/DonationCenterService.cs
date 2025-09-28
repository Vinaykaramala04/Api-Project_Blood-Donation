using BloodDonationSystem.DTOs;
using BloodDonationSystem.Interfaces;
using BloodDonationSystem.Models;
using BloodDonationSystem.Repositories;

namespace BloodDonationSystem.Services
{
    public class DonationCenterService : IDonationCenterService
    {
        private readonly IDonationCenterRepository _centerRepository;

        public DonationCenterService(IDonationCenterRepository centerRepository)
        {
            _centerRepository = centerRepository;
        }

        public async Task<IEnumerable<DonationCenterDto>> GetAllCentersAsync()
        {
            var centers = await _centerRepository.GetAllAsync();
            return centers.Select(MapToDto);
        }

        public async Task<DonationCenterDto?> GetCenterByIdAsync(int id)
        {
            var center = await _centerRepository.GetByIdAsync(id);
            return center != null ? MapToDto(center) : null;
        }

        public async Task<IEnumerable<DonationCenterDto>> GetActiveCentersAsync()
        {
            var centers = await _centerRepository.GetActiveCentersAsync();
            return centers.Select(MapToDto);
        }

        public async Task<DonationCenterDto> CreateCenterAsync(DonationCenterDto centerDto)
        {
            var center = MapToEntity(centerDto);
            var createdCenter = await _centerRepository.AddAsync(center);
            return MapToDto(createdCenter);
        }

        public async Task<DonationCenterDto> UpdateCenterAsync(DonationCenterDto centerDto)
        {
            var center = MapToEntity(centerDto);
            var updatedCenter = await _centerRepository.UpdateAsync(center);
            return MapToDto(updatedCenter);
        }

        public async Task<bool> DeleteCenterAsync(int id)
        {
            return await _centerRepository.DeleteAsync(id);
        }

        public async Task<bool> ActivateCenterAsync(int id)
        {
            var center = await _centerRepository.GetByIdAsync(id);
            if (center == null) return false;

            center.IsActive = true;
            await _centerRepository.UpdateAsync(center);
            return true;
        }

        public async Task<bool> DeactivateCenterAsync(int id)
        {
            var center = await _centerRepository.GetByIdAsync(id);
            if (center == null) return false;

            center.IsActive = false;
            await _centerRepository.UpdateAsync(center);
            return true;
        }

        private static DonationCenterDto MapToDto(DonationCenter center)
        {
            return new DonationCenterDto
            {
                CenterId = center.CenterId,
                CenterName = center.CenterName,
                Address = center.Address,
                Phone = center.Phone,
                IsActive = center.IsActive
            };
        }

        private static DonationCenter MapToEntity(DonationCenterDto centerDto)
        {
            return new DonationCenter
            {
                CenterId = centerDto.CenterId,
                CenterName = centerDto.CenterName,
                Address = centerDto.Address,
                Phone = centerDto.Phone,
                IsActive = centerDto.IsActive
            };
        }
    }
}