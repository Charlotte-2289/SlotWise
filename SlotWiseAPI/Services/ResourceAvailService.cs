using Microsoft.EntityFrameworkCore;
using SlotWiseAPI.Data;
using SlotWiseAPI.Dtos;
using SlotWiseAPI.Models;

namespace SlotWiseAPI.Services
{
    public class ResourceAvailService : IResourceAvailService
    {
        private readonly ApplicationContext _context;

        public ResourceAvailService(ApplicationContext context)
        {
            _context = context;
        }

        async Task<ResourceAvailabilityResponse> IResourceAvailService.CreateAvailabiltyAsync(CreateResourceAvailability dto)
        {
            //First check if the resource exists
            var resource= await _context.Resources.FirstOrDefaultAsync(r=>r.ResourceId==dto.ResourceId);
            
            if (resource ==null)
            {
                throw new InvalidOperationException("The resource doesn't exist");
            }
            //Validate the operating hours
            if (dto.OpeningTime >= dto.ClosingTime)
            {
                throw new InvalidOperationException("The opening time should be earlier that the closing time");
            }
            //check if the availability for that resource exists
            bool availabilityExists = await _context.ResourcesAvailability
                .AnyAsync(a=>a.ResourceId==dto.ResourceId &&
                          a.Day_Of_Week==dto.Day_of_Week);
            if (availabilityExists)
            {
                throw new InvalidOperationException("Availability of this resource for this day already exist");
            }

            var availability = new ResourceAvailabilityItem { 
               AvailabilityId=Guid.NewGuid(),
               Day_Of_Week=dto.Day_of_Week,
               OpeningTime=dto.OpeningTime,
               ClosingTime=dto.ClosingTime,
               ResourceId=dto.ResourceId,
            };
            await _context.ResourcesAvailability.AddAsync(availability);
            _context.SaveChanges();
            return MapToResAvailResponse(availability);
        }

       
        async  Task<bool> IResourceAvailService.DeleteAvailabilityAsync(Guid availabilityId)
        {
            var availability = await _context.ResourcesAvailability
                .FirstOrDefaultAsync(
                    a => a.AvailabilityId == availabilityId);

            if (availability == null)
                return false;

            _context.ResourcesAvailability.Remove(availability);

            await _context.SaveChangesAsync();

            return true;
        }
        //Get all the availabilities for that resource for the week
        async Task<List<ResourceAvailabilityResponse>> IResourceAvailService.GetAvailabiltyAsync(Guid resourceId)
        {
            //First check whether the resource exists
            var resource = await _context.Resources.FirstOrDefaultAsync(r => r.ResourceId == resourceId);

            if (resource == null)
            {
                throw new InvalidOperationException("The resource doesn't exist");
            }
            //get all the avaliabilities
            var availability = await _context.ResourcesAvailability
                .AsNoTracking()
                .Where(a => a.ResourceId == resourceId)
                
                .ToListAsync();

            return availability.Select(a => MapToResAvailResponse(a)).ToList();
        }

        async Task<ResourceAvailabilityResponse> IResourceAvailService.UpdateAvailabilityAsync(Guid availabilityId, UpdateResourceAvailability dto)
        {
            var availability = await _context.ResourcesAvailability
                .FirstOrDefaultAsync(
                    a => a.AvailabilityId == availabilityId);

            if (availability == null)
                return null;

            if (dto.OpeningTime >= dto.ClosingTime)
                throw new InvalidOperationException(
                    "Opening time must be earlier than closing time.");

            // Check whether another record already uses this day
            bool availabilityExists = await _context.ResourcesAvailability
                .AnyAsync(a =>
                    a.ResourceId == availability.ResourceId &&
                    a.Day_Of_Week == dto.Day_Of_Week &&
                    a.AvailabilityId != availabilityId);

            if (availabilityExists)
                throw new InvalidOperationException(
                    "Availability for this day already exists.");

            availability.Day_Of_Week = dto.Day_Of_Week;
            availability.OpeningTime = dto.OpeningTime;
            availability.ClosingTime = dto.ClosingTime;

            await _context.SaveChangesAsync();
            return MapToResAvailResponse(availability);
        }

        private ResourceAvailabilityResponse MapToResAvailResponse(ResourceAvailabilityItem availability)
        {
            return new ResourceAvailabilityResponse
            {
                AvailabilityId = availability.AvailabilityId,
                ResourceId = availability.ResourceId,
                Day_Of_Week = availability.Day_Of_Week,
                OpeningTime = availability.OpeningTime,
                ClosingTime = availability.ClosingTime
            };
        }
    }
}
