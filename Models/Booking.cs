using System.Reflection.Metadata.Ecma335;
using System.Security.Principal;

namespace Movie_Ticket_BookingAPI.Models
{

    public enum BookingStatus
    {
        Pending,
        Confirmed,
        Cancelled

    }
    public class Booking
    {
        public int Id { get; set; }
        
        public int UserId { get; set; }
        public User? User { get; set; }
       

        public int SeatId { get; set; }
        public Seat? Seat { get; set; }

        public DateTime BookingDate { get; set; }=DateTime.UtcNow;
        public BookingStatus Status { get; set; } = BookingStatus.Pending;

    }
}
