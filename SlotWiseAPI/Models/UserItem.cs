namespace SlotWiseAPI.Models
{
    public class UserItem
        
    {
        public Guid UserID { get; set; }

        public string FirstName { get; set; } = String.Empty;

        public string LastName { get; set; }= String.Empty;
        public string Email {  get; set; }  = String.Empty;
        public string PasswordHash {  get; set; } = String.Empty;
        //User can make many reservations
        
          public ICollection<ReservationItem> reservations { get;set;}=new List<ReservationItem>();
         
    }
}
