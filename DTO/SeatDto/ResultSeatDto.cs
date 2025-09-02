using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.DTO.SeatDto
{
    public class ResultSeatDto
    {
        public int Id { get; set; }


        public int ScreeningId { get; set; }
       
        public int SeatNumber { get; set; } 

        public bool IsBooked { get; set; } = false;
    }
}
