using System.ComponentModel.DataAnnotations;

namespace SlotWiseAPI.Dtos
{
    public class CreateResourceAvailability
    {
        [Required]
        public Guid ResourceId { get; set; }
        [Required]
        public DayOfWeek Day_of_Week { get; set; }
        [Required]
        public TimeOnly OpeningTime {  get; set; }
        [Required]
        public TimeOnly ClosingTime { get; set; }
    }
}
