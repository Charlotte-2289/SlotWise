using SlotWiseAPI.Dtos;
using SlotWiseAPI.Models;

namespace SlotWiseAPI.Services
{
    public interface IResourceAvailService
    {
        Task<ResourceAvailabilityResponse> CreateAvailabiltyAsync(CreateResourceAvailability dto);
        Task<List<ResourceAvailabilityResponse>> GetAvailabiltyAsync(Guid resourceId);
        Task<ResourceAvailabilityResponse> UpdateAvailabilityAsync(Guid availabilityId, UpdateResourceAvailability dto);
        Task<bool> DeleteAvailabilityAsync(Guid availabilityId);
    }
}
