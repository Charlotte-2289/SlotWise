using SlotWiseAPI.Models;

namespace SlotWiseAPI.Dtos
{
    public class ResourceSearch
    {
        public string? Name { get; set; }
        public string? Location { get; set; }
        public string? CategoryName { get; set; }
        public ResourceStatus? Status { get; set; }

        public int? MinimumCapacity {  get; set; }
    }
}
