namespace Movie_Ticket_BookingAPI.DTO.SeatDto
{
    public class CreateSeatDto
    {
        public int ScreeningId { get; set; }
        public int SeatNumber { get; set; } 

        public bool IsBooked { get; set; } = false;
    }
}
