using SlotWiseAPI.Models;

namespace SlotWiseAPI.Dtos
{
    public class ResourceResponse
    {
        public Guid resourceId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public int? Capacity { get; set; }
        public ResourceStatus Status { get; set; }
        public Guid CategoryId { get; set; }

        
    }
}
