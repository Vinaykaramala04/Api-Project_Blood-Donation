using BloodDonationSystem.DTOs;
using BloodDonationSystem.Interfaces;
using BloodDonationSystem.Models;
using BloodDonationSystem.Repositories;

namespace BloodDonationSystem.Services
{
    public class DonationRequestService : IDonationRequestService
    {
        private readonly IDonationRequestRepository _requestRepository;

        public DonationRequestService(IDonationRequestRepository requestRepository)
        {
            _requestRepository = requestRepository;
        }

        public async Task<IEnumerable<DonationRequestDto>> GetAllRequestsAsync()
        {
            var requests = await _requestRepository.GetAllAsync();
            return requests.Select(MapToDto);
        }

        public async Task<DonationRequestDto?> GetRequestByIdAsync(int id)
        {
            var request = await _requestRepository.GetByIdAsync(id);
            return request != null ? MapToDto(request) : null;
        }

        public async Task<IEnumerable<DonationRequestDto>> GetRequestsByBloodTypeAsync(string bloodType)
        {
            var requests = await _requestRepository.GetByBloodTypeAsync(bloodType);
            return requests.Select(MapToDto);
        }

        public async Task<IEnumerable<DonationRequestDto>> GetActiveRequestsAsync()
        {
            var requests = await _requestRepository.GetActiveRequestsAsync();
            return requests.Select(MapToDto);
        }

        public async Task<IEnumerable<DonationRequestDto>> GetUrgentRequestsAsync()
        {
            var requests = await _requestRepository.GetUrgentRequestsAsync();
            return requests.Select(MapToDto);
        }

        public async Task<DonationRequestDto> CreateRequestAsync(DonationRequestDto requestDto)
        {
            var request = MapToEntity(requestDto);
            request.RequestDate = DateTime.Now;
            request.Status = "Open";

            var createdRequest = await _requestRepository.AddAsync(request);
            return MapToDto(createdRequest);
        }

        public async Task<DonationRequestDto> UpdateRequestAsync(DonationRequestDto requestDto)
        {
            var request = MapToEntity(requestDto);
            var updatedRequest = await _requestRepository.UpdateAsync(request);
            return MapToDto(updatedRequest);
        }

        public async Task<bool> DeleteRequestAsync(int id)
        {
            return await _requestRepository.DeleteAsync(id);
        }

        public async Task<bool> FulfillRequestAsync(int id)
        {
            var request = await _requestRepository.GetByIdAsync(id);
            if (request == null) return false;

            request.Status = "Fulfilled";
            await _requestRepository.UpdateAsync(request);
            return true;
        }

        public async Task<bool> CancelRequestAsync(int id)
        {
            var request = await _requestRepository.GetByIdAsync(id);
            if (request == null) return false;

            request.Status = "Cancelled";
            await _requestRepository.UpdateAsync(request);
            return true;
        }

        private static DonationRequestDto MapToDto(DonationRequest request)
        {
            return new DonationRequestDto
            {
                RequestId = request.RequestId,
                PatientName = request.PatientName,
                BloodTypeNeeded = request.BloodTypeNeeded,
                UnitsNeeded = request.UnitsNeeded,
                Status = request.Status,
                RequestDate = request.RequestDate
            };
        }

        private static DonationRequest MapToEntity(DonationRequestDto requestDto)
        {
            return new DonationRequest
            {
                RequestId = requestDto.RequestId,
                PatientName = requestDto.PatientName,
                BloodTypeNeeded = requestDto.BloodTypeNeeded,
                UnitsNeeded = requestDto.UnitsNeeded,
                Status = requestDto.Status,
                RequestDate = requestDto.RequestDate
            };
        }
    }
}