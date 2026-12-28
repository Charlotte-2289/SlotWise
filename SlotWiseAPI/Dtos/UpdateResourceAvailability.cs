namespace SlotWiseAPI.Dtos
{
    public class UpdateResourceAvailability
    {
        public DayOfWeek Day_Of_Week { get; set; }
        public TimeOnly OpeningTime {  get; set; }
        public TimeOnly ClosingTime { get; set; }

    }
}
