namespace Movie_Ticket_BookingAPI.Models
{
    public class Cinema
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";
        public string Location { get; set; } = "";

        public List<Screening> Screenings { get; set; } = new List<Screening>();
    }
}
