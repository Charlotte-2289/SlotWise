using SlotWiseAPI.Models;

namespace SlotWiseAPI.Dtos
{
    public class ReservationResponse
    {
        public Guid ReservationId { get; set; }

        public DateTime Start_at { get; set; }
        public DateTime End_at { get; set; }
        public ReservationStatus Status { get; set; }
        public Guid UserId { get; set; }
        public Guid ResourceId { get; set; }
        public string ResourceName { get; set; } = string.Empty;
    }
}

