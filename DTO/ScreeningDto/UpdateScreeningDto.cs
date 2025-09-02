using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.DTO.ScreeningDto
{
    public class UpdateScreeningDto
    {
        public int Id { get; set; }

        public int MovieId { get; set; }

        public int CinemaId { get; set; }
        

        public DateTime StartTime { get; set; } = DateTime.UtcNow;
    }
}
