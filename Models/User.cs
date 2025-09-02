namespace Movie_Ticket_BookingAPI.Models
{
    public class User
    {
        public int Id { get; set; }

        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";

        public List<Booking> Bookings { get; set; } = new List<Booking>();

    }
}
