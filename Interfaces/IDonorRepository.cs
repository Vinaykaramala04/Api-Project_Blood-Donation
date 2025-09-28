using BloodDonationSystem.Models;

namespace BloodDonationSystem.Interfaces
{
    public interface IDonorRepository : IGenericRepository<Donor>
    {
        Task<Donor?> GetByUserIdAsync(int userId);
        Task<IEnumerable<Donor>> GetByBloodTypeAsync(string bloodType);
        Task<IEnumerable<Donor>> GetEligibleDonorsAsync();
        Task<IEnumerable<Donor>> GetDonorsByLastDonationDateAsync(DateTime fromDate);
    }
}