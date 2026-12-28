using Microsoft.AspNetCore.Mvc;
using SlotWiseAPI.Dtos;
using SlotWiseAPI.Services;
using System.Runtime.InteropServices;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SlotWiseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourceCategoryController : ControllerBase
    {
        private readonly IResourceCategoryService _resourceCategoryService;

        public ResourceCategoryController(IResourceCategoryService resourceCategoryService)
        {
            _resourceCategoryService = resourceCategoryService;
        }

        //Create resource category
        [HttpPost("create_category")]
        public async Task<ActionResult<ResourceCategoryResponse>> CreateCategory([FromBody] CreateResourceCategory request)
        {
            try
            {
                var category = await _resourceCategoryService.CreateCategoryAsync(request);

                return Ok(category);


            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
        //get all categories
        [HttpGet]
        public async Task<ActionResult<ResourceCategoryResponse>> CetAllCategories()
        {
            try
            {
                var categories = await _resourceCategoryService.GetAllCategoriesAsync();

                return Ok(categories);

            }
            catch (InvalidOperationException ex) {
                return Conflict(new { message = ex.Message });
            }

        }
        //Get a categori by id
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ResourceCategoryResponse>> GetCategoryById(Guid id) {

            try
            {
                var category = await _resourceCategoryService.GetCategoryByIdAsync(id);
                return Ok(category);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        //Update a category
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ResourceCategoryResponse>> UpdateCategory(Guid id, [FromBody] UpdateResourceCategory dto)
        {
            try
            {

                var category = await _resourceCategoryService.UpdateCategoryAsync(id, dto);

                return Ok(category);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    } 
}
