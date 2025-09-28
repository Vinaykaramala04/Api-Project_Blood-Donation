using BloodDonationSystem.DTOs;

namespace BloodDonationSystem.Interfaces
{
    public interface IDonorService
    {
        Task<IEnumerable<DonorDto>> GetAllDonorsAsync();
        Task<DonorDto?> GetDonorByIdAsync(int id);
        Task<DonorDto?> GetDonorByUserIdAsync(int userId);
        Task<IEnumerable<DonorDto>> GetDonorsByBloodTypeAsync(string bloodType);
        Task<IEnumerable<DonorDto>> GetEligibleDonorsAsync();
        Task<DonorDto> CreateDonorAsync(DonorDto donorDto);
        Task<DonorDto> UpdateDonorAsync(DonorDto donorDto);
        Task<bool> DeleteDonorAsync(int id);
        Task<bool> UpdateLastDonationDateAsync(int donorId, DateTime donationDate);
    }
}