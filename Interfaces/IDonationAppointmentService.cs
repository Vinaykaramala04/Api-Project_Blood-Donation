using BloodDonationSystem.DTOs;

namespace BloodDonationSystem.Interfaces
{
    public interface IDonationAppointmentService
    {
        Task<IEnumerable<DonationAppointmentDto>> GetAllAppointmentsAsync();
        Task<DonationAppointmentDto?> GetAppointmentByIdAsync(int id);
        Task<IEnumerable<DonationAppointmentDto>> GetAppointmentsByDonorIdAsync(int donorId);
        Task<IEnumerable<DonationAppointmentDto>> GetAppointmentsByCenterIdAsync(int centerId);
        Task<IEnumerable<DonationAppointmentDto>> GetAppointmentsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<DonationAppointmentDto> CreateAppointmentAsync(DonationAppointmentDto appointmentDto);
        Task<DonationAppointmentDto> UpdateAppointmentAsync(DonationAppointmentDto appointmentDto);
        Task<bool> DeleteAppointmentAsync(int id);
        Task<bool> CancelAppointmentAsync(int id);
        Task<bool> CompleteAppointmentAsync(int id);
    }
}