using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.DTO.MovieDto
{
    public class ResultMovieDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Duration { get; set; }
        public decimal Rating { get; set; }

        public List<ResultMovieScreeningDto> Screenings { get; set; } = new List<ResultMovieScreeningDto>();
        public List<ResultMovieReviewDto> Reviews { get; set; } = new List<ResultMovieReviewDto>();

    }
}
