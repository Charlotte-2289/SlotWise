namespace SlotWiseAPI.Models
{
    public class ReservationItem
    {
        public Guid ReservationId { get; set;  }

        public DateTime Start_at { get; set; }

        public DateTime End_at { get; set; }

        public ReservationStatus Status { get; set; } = ReservationStatus.Confirmed;

        //foreign keys
        public Guid UserId { get; set; }
        public Guid ResourceId { get; set; }

        //Navigation properties

        public UserItem user { get; set; } = null!;
        public ResourceItem resource { get; set; } = null!;

    }
}
