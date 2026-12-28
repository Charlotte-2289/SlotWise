using System.ComponentModel.DataAnnotations;

namespace SlotWiseAPI.Dtos
{
    public class CreateReservation
    {
        [Required]
        public Guid ResourceId { get; set; }
        [Required]
        public DateTime Start_at { get; set; }
        [Required]
        public DateTime End_at {  get; set; }
    }
}
