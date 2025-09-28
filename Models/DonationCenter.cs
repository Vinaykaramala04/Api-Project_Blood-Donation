using System.ComponentModel.DataAnnotations;

namespace BloodDonationSystem.Models
{
    public class DonationCenter
    {
        [Key]
        public int CenterId { get; set; }

        [Required]
        public string CenterName { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // Navigation (One-to-Many with Appointments)
        public ICollection<DonationAppointment> Appointments { get; set; } = new List<DonationAppointment>();
    }
}
