namespace Movie_Ticket_BookingAPI.DTO.ReviewDto
{
    public class ResultReviewDto
    {

        public int Id { get; set; }
        public int MovieId { get; set; }

        public int Score { get; set; }

        public string Comment { get; set; } = "";
    }
}
