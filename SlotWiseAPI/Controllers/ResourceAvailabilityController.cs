using Microsoft.AspNetCore.Mvc;
using SlotWiseAPI.Dtos;
using SlotWiseAPI.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SlotWiseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourceAvailabilityController : ControllerBase
    {
        private readonly IResourceAvailService _resourceAvailService;

        public ResourceAvailabilityController(IResourceAvailService resourceAvailService)
        {
            _resourceAvailService = resourceAvailService;
        }

        [HttpPost("create_availability")]
        public async Task<ActionResult> CreateAvailability([FromBody]CreateResourceAvailability request)
        {
            try
            {
                var result = await _resourceAvailService.CreateAvailabiltyAsync(request);
                return Ok(result);

            }catch(InvalidOperationException ex)
            {
                return Conflict(new {message=ex.Message});

            }
        }
        [HttpGet("availabilities/{id:guid}")]
        public async Task<ActionResult> GetAllAvalailabilities(Guid id)
        {
            try
            {
                var result = await _resourceAvailService.GetAvailabiltyAsync(id);
                return Ok(result);

            }catch(InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
        [HttpPut("updateavail/{id:guid}")]
        public async Task<ActionResult> UpdateAvailability(Guid id, [FromQuery] UpdateResourceAvailability dto)
        {
            try
            {
                var result = await _resourceAvailService.UpdateAvailabilityAsync(id, dto);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
        [HttpDelete("deleteAvail/{id:guid}")]
        public async Task<ActionResult> DeleteAvailability(Guid id)
        {
            try
            {
                var result = await _resourceAvailService.DeleteAvailabilityAsync(id);
                return Ok(result);

            }catch(InvalidOperationException ex)
            {
                return Conflict(new {message=ex.Message});
            }
        }
    }
}
