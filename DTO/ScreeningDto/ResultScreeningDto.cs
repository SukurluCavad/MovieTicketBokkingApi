using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.DTO.ScreeningDto
{
    public class ResultScreeningDto
    {
        public int Id { get; set; }

        public int MovieId { get; set; }
        


        public int CinemaId { get; set; }
        

        public DateTime StartTime { get; set; } = DateTime.UtcNow;

        public List<ResultScreeningSeatDto> Seats { get; set; } = new List<ResultScreeningSeatDto>();
    }
}
