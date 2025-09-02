using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.DTO.ScreeningDto
{
    public class CreateScreeningDto
    {
        public int MovieId { get; set; }
        public int CinemaId { get; set; }
       
    }
}
