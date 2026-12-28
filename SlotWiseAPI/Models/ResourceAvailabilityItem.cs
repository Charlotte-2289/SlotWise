namespace SlotWiseAPI.Models
{
    public class ResourceAvailabilityItem
    {
        public Guid AvailabilityId { get; set; }

        public DayOfWeek Day_Of_Week { get; set; }

        public TimeOnly OpeningTime {  get; set; }
        public TimeOnly ClosingTime { get; set; }

        //Foreign key
        public Guid ResourceId {  get; set; }

        //Navigation property
        public ResourceItem Resource { get; set; } = null!;
    }
}
