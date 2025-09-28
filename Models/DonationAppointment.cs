using System.ComponentModel.DataAnnotations;

namespace BloodDonationSystem.Models
{
    public class DonationAppointment
    {
        [Key] // <- add this
        public int AppointmentId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        public string Status { get; set; } = "Scheduled";

        // Foreign Keys
        public int DonorId { get; set; }
        public int CenterId { get; set; }

        // Navigation
        public Donor Donor { get; set; } = null!;
        public DonationCenter Center { get; set; } = null!;
    }
}
