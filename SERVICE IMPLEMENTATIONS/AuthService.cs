using BloodDonationSystem.DTOs;
using BloodDonationSystem.Interfaces;
using BloodDonationSystem.Models;
using System.Security.Cryptography;
using System.Text;

namespace BloodDonationSystem.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IDonorRepository _donorRepository;
        private readonly TokenService _tokenService;

        public AuthService(IUserRepository userRepository, IDonorRepository donorRepository, TokenService tokenService)
        {
            _userRepository = userRepository;
            _donorRepository = donorRepository;
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
        {
            if (loginDto == null || string.IsNullOrEmpty(loginDto.Username) || string.IsNullOrEmpty(loginDto.Password))
                return null;

            var user = await _userRepository.GetByUsernameAsync(loginDto.Username);
            if (user == null || string.IsNullOrEmpty(user.PasswordHash) || !VerifyPassword(loginDto.Password, user.PasswordHash))
                return null;

            var token = _tokenService.GenerateJwtToken(user);

            return new AuthResponseDto
            {
                Token = token,
                Expires = DateTime.UtcNow.AddHours(24),
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                UserId = user.UserId,
                DonorId = user.Donor?.DonorId
            };
        }

        public async Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto)
        {
            if (registerDto == null)
                throw new InvalidOperationException("Invalid registration data");

            if (await _userRepository.UsernameExistsAsync(registerDto.Username))
                throw new InvalidOperationException("Username already exists");

            if (await _userRepository.EmailExistsAsync(registerDto.Email))
                throw new InvalidOperationException("Email already exists");

            var user = new User
            {
                Username = registerDto.Username,
                Email = registerDto.Email,
                PasswordHash = HashPassword(registerDto.Password),
                Role = registerDto.Role,
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepository.AddAsync(user);

            if (registerDto.Role == "Donor" &&
                !string.IsNullOrEmpty(registerDto.FirstName) &&
                !string.IsNullOrEmpty(registerDto.LastName) &&
                !string.IsNullOrEmpty(registerDto.BloodType))
            {
                var donor = new Donor
                {
                    FirstName = registerDto.FirstName,
                    LastName = registerDto.LastName,
                    BloodType = registerDto.BloodType,
                    UserId = createdUser.UserId
                };

                await _donorRepository.AddAsync(donor);
                createdUser = await _userRepository.GetByIdAsync(createdUser.UserId);
            }

            var token = _tokenService.GenerateJwtToken(createdUser);

            return new AuthResponseDto
            {
                Token = token,
                Expires = DateTime.UtcNow.AddHours(24),
                Username = createdUser.Username,
                Email = createdUser.Email,
                Role = createdUser.Role,
                UserId = createdUser.UserId,
                DonorId = createdUser.Donor?.DonorId
            };
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.PasswordHash) || !VerifyPassword(currentPassword, user.PasswordHash))
                return false;

            user.PasswordHash = HashPassword(newPassword);
            await _userRepository.UpdateAsync(user);
            return true;
        }

        public string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "BloodDonationSalt"));
            return Convert.ToBase64String(hashedBytes);
        }

        private bool VerifyPassword(string password, string hash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hash))
                return false;

            return HashPassword(password) == hash;
        }
    }
}
