using BloodDonationSystem.Data;
using BloodDonationSystem.Interfaces;
using BloodDonationSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSystem.Repositories
{
    public class DonationRequestRepository : GenericRepository<DonationRequest>, IDonationRequestRepository
    {
        public DonationRequestRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<DonationRequest>> GetByBloodTypeAsync(string bloodType)
        {
            return await _dbSet
                .Include(r => r.Donors)
                .Where(r => r.BloodTypeNeeded == bloodType)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<DonationRequest>> GetByStatusAsync(string status)
        {
            return await _dbSet
                .Include(r => r.Donors)
                .Where(r => r.Status == status)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<DonationRequest>> GetActiveRequestsAsync()
        {
            return await _dbSet
                .Include(r => r.Donors)
                .Where(r => r.Status == "Open" || r.Status == "Pending")
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<DonationRequest>> GetUrgentRequestsAsync()
        {
            var urgentDate = DateTime.Now.AddDays(-3); // Requests older than 3 days are urgent
            return await _dbSet
                .Include(r => r.Donors)
                .Where(r => (r.Status == "Open" || r.Status == "Pending") && r.RequestDate <= urgentDate)
                .OrderBy(r => r.RequestDate)
                .ToListAsync();
        }

        public override async Task<DonationRequest?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(r => r.Donors)
                .FirstOrDefaultAsync(r => r.RequestId == id);
        }

        public override async Task<IEnumerable<DonationRequest>> GetAllAsync()
        {
            return await _dbSet
                .Include(r => r.Donors)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();
        }
    }
}