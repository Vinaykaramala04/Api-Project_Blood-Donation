using BloodDonationSystem.DTOs;
using BloodDonationSystem.Interfaces;
using BloodDonationSystem.Models;
using BloodDonationSystem.Repositories;

namespace BloodDonationSystem.Services
{
    public class DonorService : IDonorService
    {
        private readonly IDonorRepository _donorRepository;

        public DonorService(IDonorRepository donorRepository)
        {
            _donorRepository = donorRepository;
        }

        public async Task<IEnumerable<DonorDto>> GetAllDonorsAsync()
        {
            var donors = await _donorRepository.GetAllAsync();
            return donors.Select(MapToDto);
        }

        public async Task<DonorDto?> GetDonorByIdAsync(int id)
        {
            var donor = await _donorRepository.GetByIdAsync(id);
            return donor != null ? MapToDto(donor) : null;
        }

        public async Task<DonorDto?> GetDonorByUserIdAsync(int userId)
        {
            var donor = await _donorRepository.GetByUserIdAsync(userId);
            return donor != null ? MapToDto(donor) : null;
        }

        public async Task<IEnumerable<DonorDto>> GetDonorsByBloodTypeAsync(string bloodType)
        {
            var donors = await _donorRepository.GetByBloodTypeAsync(bloodType);
            return donors.Select(MapToDto);
        }

        public async Task<IEnumerable<DonorDto>> GetEligibleDonorsAsync()
        {
            var donors = await _donorRepository.GetEligibleDonorsAsync();
            return donors.Select(MapToDto);
        }

        public async Task<DonorDto> CreateDonorAsync(DonorDto donorDto)
        {
            var donor = MapToEntity(donorDto);
            var createdDonor = await _donorRepository.AddAsync(donor);
            return MapToDto(createdDonor);
        }

        public async Task<DonorDto> UpdateDonorAsync(DonorDto donorDto)
        {
            var donor = MapToEntity(donorDto);
            var updatedDonor = await _donorRepository.UpdateAsync(donor);
            return MapToDto(updatedDonor);
        }

        public async Task<bool> DeleteDonorAsync(int id)
        {
            return await _donorRepository.DeleteAsync(id);
        }

        public async Task<bool> UpdateLastDonationDateAsync(int donorId, DateTime donationDate)
        {
            var donor = await _donorRepository.GetByIdAsync(donorId);
            if (donor == null) return false;

            donor.LastDonationDate = donationDate;
            await _donorRepository.UpdateAsync(donor);
            return true;
        }

        private static DonorDto MapToDto(Donor donor)
        {
            return new DonorDto
            {
                DonorId = donor.DonorId,
                FirstName = donor.FirstName,
                LastName = donor.LastName,
                BloodType = donor.BloodType,
                LastDonationDate = donor.LastDonationDate,
                UserId = donor.UserId
            };
        }

        private static Donor MapToEntity(DonorDto donorDto)
        {
            return new Donor
            {
                DonorId = donorDto.DonorId,
                FirstName = donorDto.FirstName,
                LastName = donorDto.LastName,
                BloodType = donorDto.BloodType,
                LastDonationDate = donorDto.LastDonationDate,
                UserId = donorDto.UserId
            };
        }
    }
}