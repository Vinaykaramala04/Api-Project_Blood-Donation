using BloodDonationSystem.Data;
using BloodDonationSystem.Interfaces;
using BloodDonationSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSystem.Repositories
{
    public class DonationAppointmentRepository : GenericRepository<DonationAppointment>, IDonationAppointmentRepository
    {
        public DonationAppointmentRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<DonationAppointment>> GetByDonorIdAsync(int donorId)
        {
            return await _dbSet
                .Include(a => a.Donor)
                .Include(a => a.Center)
                .Where(a => a.DonorId == donorId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<DonationAppointment>> GetByCenterIdAsync(int centerId)
        {
            return await _dbSet
                .Include(a => a.Donor)
                .Include(a => a.Center)
                .Where(a => a.CenterId == centerId)
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<DonationAppointment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Include(a => a.Donor)
                .Include(a => a.Center)
                .Where(a => a.AppointmentDate >= startDate && a.AppointmentDate <= endDate)
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<DonationAppointment>> GetByStatusAsync(string status)
        {
            return await _dbSet
                .Include(a => a.Donor)
                .Include(a => a.Center)
                .Where(a => a.Status == status)
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<bool> HasConflictingAppointmentAsync(int donorId, DateTime appointmentDate)
        {
            var conflictStart = appointmentDate.AddHours(-2);
            var conflictEnd = appointmentDate.AddHours(2);

            return await _dbSet.AnyAsync(a =>
                a.DonorId == donorId &&
                a.Status != "Cancelled" &&
                a.AppointmentDate >= conflictStart &&
                a.AppointmentDate <= conflictEnd);
        }

        public override async Task<DonationAppointment?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(a => a.Donor)
                .Include(a => a.Center)
                .FirstOrDefaultAsync(a => a.AppointmentId == id);
        }

        public override async Task<IEnumerable<DonationAppointment>> GetAllAsync()
        {
            return await _dbSet
                .Include(a => a.Donor)
                .Include(a => a.Center)
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();
        }
    }
}