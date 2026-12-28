using SlotWiseAPI.Dtos;

namespace SlotWiseAPI.Services
{
    public interface IResourceService
    {
       public Task <ResourceResponse> CreateResourceAsync (CreateResource dto);
      public   Task<List<ResourceResponse>> GetAllResourcesAsync();
        public Task<ResourceResponse> GetResourceById(Guid resourceId);
       public Task<ResourceResponse> UpdateResource(Guid resourceId, UpdateResource dto);

       public Task<List<ResourceResponse>> SearchResources(ResourceSearch filters);

    }
}
