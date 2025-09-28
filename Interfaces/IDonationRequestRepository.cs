using BloodDonationSystem.Models;

namespace BloodDonationSystem.Interfaces
{
    public interface IDonationRequestRepository : IGenericRepository<DonationRequest>
    {
        Task<IEnumerable<DonationRequest>> GetByBloodTypeAsync(string bloodType);
        Task<IEnumerable<DonationRequest>> GetByStatusAsync(string status);
        Task<IEnumerable<DonationRequest>> GetActiveRequestsAsync();
        Task<IEnumerable<DonationRequest>> GetUrgentRequestsAsync();
    }
}