using Microsoft.EntityFrameworkCore;
using SlotWiseAPI.Data;
using SlotWiseAPI.Dtos;
using SlotWiseAPI.Models;

namespace SlotWiseAPI.Services
{
    public class ResourceService : IResourceService
    {
        private readonly ApplicationContext _context;

        //Dependency injection through constructor
        public ResourceService(ApplicationContext context)
        {
            _context = context;
        }

        async Task<ResourceResponse> IResourceService.CreateResourceAsync(CreateResource dto)
        {
            //get resource name
            string resourceName = dto.Name.Trim();
            //check if resource for that name exists
            bool nameExists= await _context.Resources.AnyAsync(r=>r.Name.ToLower() == resourceName.ToLower());

            if (nameExists)
            {
                throw new InvalidOperationException("A resource of that name already exists...........");
            }

            //If the name does not exist create a new resource object
            var resource = new ResourceItem { 
                ResourceId=Guid.NewGuid(),
                Name= resourceName,
                Description= dto.Description.Trim(),
                Location= dto.Location.Trim(),
                Capacity= dto.Capacity,
                CategoryId= dto.CategoryId
            };
            _context.Resources.Add(resource);
            await _context.SaveChangesAsync();

            return MapResourceResponse(resource);
        }

        //Retrieves all the resources

        async Task<List<ResourceResponse>> IResourceService.GetAllResourcesAsync()
        {
           var resources = await _context.Resources
                .AsNoTracking()
                .Include(r=>r.Category)
                .OrderBy(r=>r.Name)
                .ToListAsync();

            return resources.Select(r => MapResourceResponse(r)).ToList();
        }


        //get a resource by its id

        async Task<ResourceResponse> IResourceService.GetResourceById(Guid resourceId)
        {
            //get the resource

            var resource =  await _context.Resources
                              .FirstOrDefaultAsync(r=>r.ResourceId == resourceId);

            //if the resource for that id doesn't exist just return a null
            if (resource == null)
            {
                return null;
            }

            return MapResourceResponse(resource);
        }
       
        async Task<List<ResourceResponse>> IResourceService.SearchResources(ResourceSearch filters)
        {
            var query =  _context.Resources
                .AsNoTracking()
                .Include(r => r.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filters.Name))
            {
                string name = filters.Name.Trim();
                query = query.Where(r => r.Name == name);
            }
            if(!string.IsNullOrWhiteSpace(filters.CategoryName))
            {
                string categoryName = filters.CategoryName.Trim();
                query = query.Where(r => r.Category.Name.Contains(categoryName) );
            }
            if (!string.IsNullOrWhiteSpace(filters.Location))
            {
                string location = filters.Location.Trim();
                query = query.Where(r=>r.Location.Contains(location));
            }
            if (filters.MinimumCapacity.HasValue)
            {
                query = query.Where(r => r.Capacity >= filters.MinimumCapacity);
            }
            if (filters.Status.HasValue)
            {
                query =query.Where(r=>r.Status== filters.Status);
            }
                  
            var resources= await query.ToListAsync();
            return resources
                .Select(r=>MapResourceResponse(r)).ToList();
        }

        async Task<ResourceResponse> IResourceService.UpdateResource(Guid resourceId, UpdateResource dto)
        {
            //get the resource by id
            var resource = await _context.Resources
                .FirstOrDefaultAsync(r=>r.ResourceId == resourceId);
            //if the resource doesn't exist
            if (resource == null)
            {
                return null;
            }

            resource.Name = dto.Name;
            resource.Description = dto.Description;
            resource.Location= dto.Location;
            resource.Capacity = dto.Capacity;
            resource.Status = dto.Status;

            await _context.SaveChangesAsync();

            return MapResourceResponse(resource);

        }

        private ResourceResponse MapResourceResponse(ResourceItem resourceItem)
        {
            return new ResourceResponse {
                resourceId= resourceItem.ResourceId,
                Name= resourceItem.Name,
                Description= resourceItem.Description,
                Location= resourceItem.Location,
                Capacity    = resourceItem.Capacity,
                Status= resourceItem.Status,
                CategoryId = resourceItem.CategoryId
              
            };


        }

    }
}
