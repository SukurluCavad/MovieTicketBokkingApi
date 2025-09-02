namespace Movie_Ticket_BookingAPI.Models
{
    public class Seat
    {
        public int Id { get; set; }

       
        public int ScreeningId { get; set; }
        public Screening? Screening { get; set; }
        public int SeatNumber { get; set; }

        public bool IsBooked { get; set; }=false;
    }
}
