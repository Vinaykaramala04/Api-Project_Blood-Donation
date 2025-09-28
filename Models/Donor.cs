using System.ComponentModel.DataAnnotations;

namespace BloodDonationSystem.Models
{
    // Donor Model
    public class Donor
    {
        [Key]
        public int DonorId { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string BloodType { get; set; } = string.Empty;

        public DateTime? LastDonationDate { get; set; }

        // Foreign Key
        [Required]
        public int UserId { get; set; }

        // Navigation - make it nullable to avoid validation errors
        public User? User { get; set; }

        public ICollection<DonationAppointment> Appointments { get; set; } = new List<DonationAppointment>();

        // Many-to-Many relation with DonationRequest
        public ICollection<DonationRequest> Requests { get; set; } = new List<DonationRequest>();
    }
}
