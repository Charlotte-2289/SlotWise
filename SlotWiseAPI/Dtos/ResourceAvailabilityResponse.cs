namespace SlotWiseAPI.Dtos
{
    public class ResourceAvailabilityResponse
    {
        public Guid AvailabilityId { get; set; }
        public DayOfWeek Day_Of_Week { get; set; }
        public TimeOnly OpeningTime { get; set; }
        public TimeOnly ClosingTime { get; set; }
        public Guid ResourceId { get; set; }
    }
}
