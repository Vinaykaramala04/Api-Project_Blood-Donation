namespace BloodDonationSystem.DTOs
{
    public class DonationAppointmentDto
    {
        public int AppointmentId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = "Scheduled";

        // FKs
        public int DonorId { get; set; }
        public int CenterId { get; set; }
    }
}
