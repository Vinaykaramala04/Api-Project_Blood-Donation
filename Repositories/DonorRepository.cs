using BloodDonationSystem.Data;
using BloodDonationSystem.Interfaces;
using BloodDonationSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSystem.Repositories
{
    public class DonorRepository : GenericRepository<Donor>, IDonorRepository
    {
        public DonorRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Donor?> GetByUserIdAsync(int userId)
        {
            return await _dbSet
                .Include(d => d.User)
                .Include(d => d.Appointments)
                .FirstOrDefaultAsync(d => d.UserId == userId);
        }

        public async Task<IEnumerable<Donor>> GetByBloodTypeAsync(string bloodType)
        {
            return await _dbSet
                .Include(d => d.User)
                .Where(d => d.BloodType == bloodType)
                .ToListAsync();
        }

        public async Task<IEnumerable<Donor>> GetEligibleDonorsAsync()
        {
            var eligibilityDate = DateTime.Now.AddDays(-56); // 8 weeks eligibility period
            return await _dbSet
                .Include(d => d.User)
                .Where(d => d.LastDonationDate == null || d.LastDonationDate <= eligibilityDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Donor>> GetDonorsByLastDonationDateAsync(DateTime fromDate)
        {
            return await _dbSet
                .Include(d => d.User)
                .Where(d => d.LastDonationDate >= fromDate)
                .OrderByDescending(d => d.LastDonationDate)
                .ToListAsync();
        }

        public override async Task<Donor?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(d => d.User)
                .Include(d => d.Appointments)
                .FirstOrDefaultAsync(d => d.DonorId == id);
        }

        public override async Task<IEnumerable<Donor>> GetAllAsync()
        {
            return await _dbSet
                .Include(d => d.User)
                .Include(d => d.Appointments)
                .ToListAsync();
        }
    }
}