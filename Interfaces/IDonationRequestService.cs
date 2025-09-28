using BloodDonationSystem.DTOs;

namespace BloodDonationSystem.Interfaces
{
    public interface IDonationRequestService
    {
        Task<IEnumerable<DonationRequestDto>> GetAllRequestsAsync();
        Task<DonationRequestDto?> GetRequestByIdAsync(int id);
        Task<IEnumerable<DonationRequestDto>> GetRequestsByBloodTypeAsync(string bloodType);
        Task<IEnumerable<DonationRequestDto>> GetActiveRequestsAsync();
        Task<IEnumerable<DonationRequestDto>> GetUrgentRequestsAsync();
        Task<DonationRequestDto> CreateRequestAsync(DonationRequestDto requestDto);
        Task<DonationRequestDto> UpdateRequestAsync(DonationRequestDto requestDto);
        Task<bool> DeleteRequestAsync(int id);
        Task<bool> FulfillRequestAsync(int id);
        Task<bool> CancelRequestAsync(int id);
    }
}