namespace BloodDonationSystem.DTOs
{
    public class CreateDonationAppointmentDto
    {
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = "Scheduled";
        public int DonorId { get; set; }
        public int CenterId { get; set; }
    }
}
