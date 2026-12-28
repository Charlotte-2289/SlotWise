using Microsoft.EntityFrameworkCore;
using SlotWiseAPI.Data;
using SlotWiseAPI.Dtos;
using SlotWiseAPI.Models;
using System.Runtime.InteropServices;

namespace SlotWiseAPI.Services
{
    public class ResourceCategoryService : IResourceCategoryService
    {
        private readonly ApplicationContext _context;

        public ResourceCategoryService(ApplicationContext context)
        {
            _context = context;
        }

        //create a category 
        async Task<ResourceCategoryResponse> IResourceCategoryService.CreateCategoryAsync(CreateResourceCategory dto)
        {
            //get the category and remove empty spaces 
            var categoryName= dto.Name.Trim();

            //check whether the category name  already exists
            bool categoryExists = await _context.ResourcesCategory.AnyAsync(c=>c.Name.ToLower()==categoryName.ToLower());
             if (categoryExists)
            {
                throw new InvalidOperationException("A category with that name already exists");
            }
            var category = new ResourceCategoryItem { 
                CategoryId=Guid.NewGuid(),
                Name=categoryName,
                Description=dto.Description.Trim()
            };
            _context.ResourcesCategory.Add(category);
            await _context.SaveChangesAsync();

            return MapCategoryResponse(category);
        }


        async Task<List<ResourceCategoryResponse>>? IResourceCategoryService.GetAllCategoriesAsync()
        {
            //get all categories and order by name
            var categories = await _context.ResourcesCategory
                .AsNoTracking()
                .OrderBy(c=>c.Name)
                .ToListAsync();

            return categories.Select(MapCategoryResponse).ToList();

        }

        async Task<ResourceCategoryResponse>? IResourceCategoryService.GetCategoryByIdAsync(Guid catId)
        {
            //get the categorie with that id
            var category = await _context.ResourcesCategory
                          .AsNoTracking()
                          .FirstOrDefaultAsync(c=>c.CategoryId==catId);
            //if the category doesn't exist throw an exception
            if (category== null)
            {
                return null;
            }
            return MapCategoryResponse(category);
        }

        async Task<ResourceCategoryResponse>? IResourceCategoryService.UpdateCategoryAsync(Guid categoryID,UpdateResourceCategory dto)
        {
            //Get the category
            var category = await _context.ResourcesCategory
                           .FirstOrDefaultAsync(c => c.CategoryId == categoryID);

            //check if the category exists
            if (category == null) {
                return null;
            }
            //get the category name
            string categoryName = dto.Name.Trim();
            //if it does exist check whether the Name exists
            bool categoryNameExists = await _context.ResourcesCategory
                .AnyAsync(c => c.CategoryId != categoryID && c.Name.ToLower() == categoryName.ToLower());
            //if it does throw an exception
            if (categoryNameExists)
            {
                throw new InvalidOperationException("Category Name already exists");
            }
            category.Name = categoryName;
            category.Description = dto.Description.Trim();

            await _context.SaveChangesAsync();

            return MapCategoryResponse(category);

                      
        }
        //Convert DB entity into a response DTO
        private static ResourceCategoryResponse MapCategoryResponse (ResourceCategoryItem category)
        {
            return new ResourceCategoryResponse
            {
                CategoryID = category.CategoryId,
                Name = category.Name,
                Description = category.Description
            };

        }
    }
}
