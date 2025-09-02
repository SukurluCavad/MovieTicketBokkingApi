namespace Movie_Ticket_BookingAPI.DTO.MovieDto
{
    public class CreateMovieDto
    {
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Duration { get; set; }
    }
}
