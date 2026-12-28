namespace SlotWiseAPI.Dtos
{
    public class ReservationListDto
    {
        public Guid ReservatioId { get; set; }

        public string ResourceName { get; set; } = string.Empty;

        public string Location {  get; set; } = string.Empty;
        public DateTime Start_at {  get; set; }
        public DateTime End_at { get; set; }
        public string Status = string.Empty;

    }
}
