namespace BloodDonationSystem.DTOs
{
    public class CreateUserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty; // required for login
        public string Role { get; set; } = "Donor";
        public string? ProfileImageUrl { get; set; }

        // Optional donor info
        public CreateDonorDto? Donor { get; set; }
    }

    public class CreateDonorDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string BloodType { get; set; } = string.Empty;
        public DateTime? LastDonationDate { get; set; }
    }
}
