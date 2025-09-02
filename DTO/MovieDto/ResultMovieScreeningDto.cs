namespace Movie_Ticket_BookingAPI.DTO.MovieDto
{
    public class ResultMovieScreeningDto
    {
        public int MovieId { get; set; }
        public int CinemaId { get; set; }
        public DateTime StartTime { get; set; } = DateTime.UtcNow;
    }
}
