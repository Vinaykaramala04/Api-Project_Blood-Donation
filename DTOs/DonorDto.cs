namespace BloodDonationSystem.DTOs
{
    public class DonorDto
    {
        public int DonorId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string BloodType { get; set; } = string.Empty;
        public DateTime? LastDonationDate { get; set; }

        // FK
        public int UserId { get; set; }
    }
}
