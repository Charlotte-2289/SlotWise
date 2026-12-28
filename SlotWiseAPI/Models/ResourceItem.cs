namespace SlotWiseAPI.Models
{
    public class ResourceItem
    {
        public Guid ResourceId { get; set; }
      
        public string Name { get; set; } = string.Empty;

        public string Description { get; set;  }= string.Empty; 

        public string Location {  get; set; } = string.Empty;

        public int? Capacity {  get; set; }

        public ResourceStatus Status { get; set; } = ResourceStatus.Active;

        //Foreign key
        public Guid CategoryId { get; set; }
        //Navigation property
        public ResourceCategoryItem Category { get; set; } = null!;

        public ICollection<ReservationItem> reservations { get; set; } = new List<ReservationItem>();

        public ICollection<ResourceAvailabilityItem> ResourceAvailability { get; set; } = new List<ResourceAvailabilityItem>();
    }
}
