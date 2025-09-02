using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.DTO.CinemaDto
{
    public class ResultCinemaScreeningDto
    {
        public int MovieId { get; set; }
       


        public int CinemaId { get; set; }
        

        public DateTime StartTime { get; set; } = DateTime.UtcNow;
    }
}
