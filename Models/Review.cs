using System.Security.Principal;

namespace Movie_Ticket_BookingAPI.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int MovieId { get; set; }

        public int Score { get; set; }

        public string Comment { get; set; } = "";

        public Movie? Movie { get; set; }
    }
}
