using System.Reflection.Metadata.Ecma335;

namespace Movie_Ticket_BookingAPI.Models
{
    public class Movie
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Duration { get; set; }
        public decimal Rating { get; set; }

        public List<Screening> Screenings { get; set; } = new List<Screening>();
        public List<Review>Reviews { get; set; }= new List<Review>();   

    }
}
