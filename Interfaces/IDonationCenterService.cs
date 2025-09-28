using BloodDonationSystem.DTOs;

namespace BloodDonationSystem.Interfaces
{
    public interface IDonationCenterService
    {
        Task<IEnumerable<DonationCenterDto>> GetAllCentersAsync();
        Task<DonationCenterDto?> GetCenterByIdAsync(int id);
        Task<IEnumerable<DonationCenterDto>> GetActiveCentersAsync();
        Task<DonationCenterDto> CreateCenterAsync(DonationCenterDto centerDto);
        Task<DonationCenterDto> UpdateCenterAsync(DonationCenterDto centerDto);
        Task<bool> DeleteCenterAsync(int id);
        Task<bool> ActivateCenterAsync(int id);
        Task<bool> DeactivateCenterAsync(int id);
    }
}