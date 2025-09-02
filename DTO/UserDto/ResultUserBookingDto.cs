using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.DTO.User
{
    public class ResultUserBookingDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public int SeatId { get; set; }
        public DateTime BookingDate { get; set; } = DateTime.UtcNow;
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
    }
}
