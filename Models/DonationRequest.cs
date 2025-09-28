using System.ComponentModel.DataAnnotations;
using System.Drawing;

namespace BloodDonationSystem.Models
{
    public class DonationRequest
    {
        [Key]

        public int RequestId { get; set; }

        [Required]
        public string PatientName { get; set; } = string.Empty;

        [Required]
        public string BloodTypeNeeded { get; set; } = string.Empty;

        [Required]
        public int UnitsNeeded { get; set; }

        public string Status { get; set; } = "Open";
        
        public DateTime RequestDate { get; set; } = DateTime.Now;

        // Many-to-Many Navigation
        public ICollection<Donor> Donors { get; set; } = new List<Donor>();
    }
}

