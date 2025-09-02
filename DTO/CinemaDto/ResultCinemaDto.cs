using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.DTO.CinemaDto
{
    public class ResultCinemaDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";
        public string Location { get; set; } = "";

        public List<ResultCinemaScreeningDto> Screenings { get; set; } = new List<ResultCinemaScreeningDto>();
    }
}
