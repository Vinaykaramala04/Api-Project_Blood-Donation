namespace BloodDonationSystem.DTOs
{
    public class RegisterDto
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Donor";

        // Donor specific fields
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? BloodType { get; set; }
    }
}
