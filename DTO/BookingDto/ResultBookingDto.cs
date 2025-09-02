using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.DTO.BookingDto
{
    public class ResultBookingDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }
       


        public int SeatId { get; set; }
        

        public DateTime BookingDate { get; set; } = DateTime.UtcNow;
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
    }
}
