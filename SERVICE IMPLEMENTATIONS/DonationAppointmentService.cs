using BloodDonationSystem.DTOs;
using BloodDonationSystem.Interfaces;
using BloodDonationSystem.Models;
using BloodDonationSystem.Repositories;

namespace BloodDonationSystem.Services
{
    public class DonationAppointmentService : IDonationAppointmentService
    {
        private readonly IDonationAppointmentRepository _appointmentRepository;
        private readonly IDonorService _donorService;

        public DonationAppointmentService(
            IDonationAppointmentRepository appointmentRepository,
            IDonorService donorService)
        {
            _appointmentRepository = appointmentRepository;
            _donorService = donorService;
        }

        public async Task<IEnumerable<DonationAppointmentDto>> GetAllAppointmentsAsync()
        {
            var appointments = await _appointmentRepository.GetAllAsync();
            return appointments.Select(MapToDto);
        }

        public async Task<DonationAppointmentDto?> GetAppointmentByIdAsync(int id)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);
            return appointment != null ? MapToDto(appointment) : null;
        }

        public async Task<IEnumerable<DonationAppointmentDto>> GetAppointmentsByDonorIdAsync(int donorId)
        {
            var appointments = await _appointmentRepository.GetByDonorIdAsync(donorId);
            return appointments.Select(MapToDto);
        }

        public async Task<IEnumerable<DonationAppointmentDto>> GetAppointmentsByCenterIdAsync(int centerId)
        {
            var appointments = await _appointmentRepository.GetByCenterIdAsync(centerId);
            return appointments.Select(MapToDto);
        }

        public async Task<IEnumerable<DonationAppointmentDto>> GetAppointmentsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var appointments = await _appointmentRepository.GetByDateRangeAsync(startDate, endDate);
            return appointments.Select(MapToDto);
        }

        public async Task<DonationAppointmentDto> CreateAppointmentAsync(DonationAppointmentDto appointmentDto)
        {
            // Check for conflicting appointments
            var hasConflict = await _appointmentRepository.HasConflictingAppointmentAsync(
                appointmentDto.DonorId, appointmentDto.AppointmentDate);

            if (hasConflict)
                throw new InvalidOperationException("Donor already has an appointment scheduled at this time.");

            var appointment = MapToEntity(appointmentDto);
            var createdAppointment = await _appointmentRepository.AddAsync(appointment);
            return MapToDto(createdAppointment);
        }

        public async Task<DonationAppointmentDto> UpdateAppointmentAsync(DonationAppointmentDto appointmentDto)
        {
            var appointment = MapToEntity(appointmentDto);
            var updatedAppointment = await _appointmentRepository.UpdateAsync(appointment);
            return MapToDto(updatedAppointment);
        }

        public async Task<bool> DeleteAppointmentAsync(int id)
        {
            return await _appointmentRepository.DeleteAsync(id);
        }

        public async Task<bool> CancelAppointmentAsync(int id)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);
            if (appointment == null) return false;

            appointment.Status = "Cancelled";
            await _appointmentRepository.UpdateAsync(appointment);
            return true;
        }

        public async Task<bool> CompleteAppointmentAsync(int id)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);
            if (appointment == null) return false;

            appointment.Status = "Completed";
            await _appointmentRepository.UpdateAsync(appointment);

            // Update donor's last donation date
            await _donorService.UpdateLastDonationDateAsync(appointment.DonorId, appointment.AppointmentDate);

            return true;
        }

        private static DonationAppointmentDto MapToDto(DonationAppointment appointment)
        {
            return new DonationAppointmentDto
            {
                AppointmentId = appointment.AppointmentId,
                AppointmentDate = appointment.AppointmentDate,
                Status = appointment.Status,
                DonorId = appointment.DonorId,
                CenterId = appointment.CenterId
            };
        }

        private static DonationAppointment MapToEntity(DonationAppointmentDto appointmentDto)
        {
            return new DonationAppointment
            {
                AppointmentId = appointmentDto.AppointmentId,
                AppointmentDate = appointmentDto.AppointmentDate,
                Status = appointmentDto.Status,
                DonorId = appointmentDto.DonorId,
                CenterId = appointmentDto.CenterId
            };
        }
    }
}
