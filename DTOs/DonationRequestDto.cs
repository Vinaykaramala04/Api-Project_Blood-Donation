namespace BloodDonationSystem.DTOs
{
    public class DonationRequestDto
    {
        public int RequestId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string BloodTypeNeeded { get; set; } = string.Empty;
        public int UnitsNeeded { get; set; }
        public string Status { get; set; } = "Open";
        public DateTime RequestDate { get; set; }
    }
}
