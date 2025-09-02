namespace Movie_Ticket_BookingAPI.Models
{
    public class Screening
    {
        public int Id { get; set; }
       
        public int MovieId { get; set; }
        public Movie? Movie { get; set; }
       

        public int CinemaId { get; set; }
        public Cinema? Cinema { get; set; }

        public DateTime StartTime { get; set; } = DateTime.UtcNow;

        public List<Seat> Seats { get; set; } = new List<Seat>();
    }
}
