using SlotWiseAPI.Dtos;

namespace SlotWiseAPI.Services
{
    public interface IResourceCategoryService
    {
        public Task<ResourceCategoryResponse> CreateCategoryAsync(CreateResourceCategory dto);
        public Task<List<ResourceCategoryResponse>>? GetAllCategoriesAsync();
        public Task<ResourceCategoryResponse>?GetCategoryByIdAsync(Guid catId);
        public Task<ResourceCategoryResponse>? UpdateCategoryAsync(Guid categoryID,UpdateResourceCategory dto);
       
    }
}
