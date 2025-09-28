using BloodDonationSystem.Models;

namespace BloodDonationSystem.Interfaces
{
    public interface IDonationAppointmentRepository : IGenericRepository<DonationAppointment>
    {
        Task<IEnumerable<DonationAppointment>> GetByDonorIdAsync(int donorId);
        Task<IEnumerable<DonationAppointment>> GetByCenterIdAsync(int centerId);
        Task<IEnumerable<DonationAppointment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<DonationAppointment>> GetByStatusAsync(string status);
        Task<bool> HasConflictingAppointmentAsync(int donorId, DateTime appointmentDate);
    }
}