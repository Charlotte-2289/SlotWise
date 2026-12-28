using Microsoft.AspNetCore.Mvc;
using SlotWiseAPI.Dtos;
using SlotWiseAPI.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SlotWiseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourceController : ControllerBase
    {
        private readonly IResourceService _resourceService;

        public ResourceController(IResourceService resourceService)
        {
            _resourceService = resourceService;
        }

        [HttpPost("create_resource")]
        public async Task<ActionResult> CreateResource([FromBody]CreateResource request)
        {
            try
            {
                var resource = await _resourceService.CreateResourceAsync(request);
                return Ok(resource);
            }catch(InvalidOperationException ex)
            {
                return Conflict(new {message=ex.Message});
            }
        }

        [HttpGet("resources")]
        public async Task<ActionResult> GetAllResources()
        {
            try
            {
                var resources = await _resourceService.GetAllResourcesAsync();
                return Ok(resources);

            }catch(InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetResourceById(Guid id)
        {
            try
            {
                var resource = await _resourceService.GetResourceById(id);
                return Ok(resource);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPut("update/{id:guid}")]
        public async Task<ActionResult> UpdateResource(Guid id, [FromBody] UpdateResource request)
        {
            try
            {
              var result = await _resourceService.UpdateResource(id, request);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new {message=ex.Message});
            }
        }

        [HttpGet("search")]
        public async Task<ActionResult> SearchResource([FromQuery] ResourceSearch filters) { 
           
            try
            {
                var result = await _resourceService.SearchResources(filters);
                return Ok(result);
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}
