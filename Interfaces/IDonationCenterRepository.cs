using BloodDonationSystem.Models;

namespace BloodDonationSystem.Interfaces
{
    public interface IDonationCenterRepository : IGenericRepository<DonationCenter>
    {
        Task<IEnumerable<DonationCenter>> GetActiveCentersAsync();
        Task<DonationCenter?> GetByNameAsync(string centerName);
    }
}