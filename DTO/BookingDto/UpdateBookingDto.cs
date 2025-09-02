using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.DTO.BookingDto
{
    public class UpdateBookingDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }
       


        public int SeatId { get; set; }
      

       
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
    }
}
