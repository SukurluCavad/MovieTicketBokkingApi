using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.DTO.ScreeningDto
{
    public class ResultScreeningSeatDto
    {
        public int ScreeningId { get; set; }
       
        public int SeatNumber { get; set; }

        public bool IsBooked { get; set; } = false;
    }
}
