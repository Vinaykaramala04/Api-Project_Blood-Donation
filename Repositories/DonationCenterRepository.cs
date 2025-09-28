using BloodDonationSystem.Data;
using BloodDonationSystem.Interfaces;
using BloodDonationSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSystem.Repositories
{
    public class DonationCenterRepository : GenericRepository<DonationCenter>, IDonationCenterRepository
    {
        public DonationCenterRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<DonationCenter>> GetActiveCentersAsync()
        {
            return await _dbSet
                .Where(c => c.IsActive)
                .ToListAsync();
        }

        public async Task<DonationCenter?> GetByNameAsync(string centerName)
        {
            return await _dbSet
                .FirstOrDefaultAsync(c => c.CenterName == centerName);
        }

        public override async Task<DonationCenter?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(c => c.Appointments)
                .FirstOrDefaultAsync(c => c.CenterId == id);
        }

        public override async Task<IEnumerable<DonationCenter>> GetAllAsync()
        {
            return await _dbSet
                .Include(c => c.Appointments)
                .ToListAsync();
        }
    }
}