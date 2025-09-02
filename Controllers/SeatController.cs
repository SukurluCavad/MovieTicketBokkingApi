using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie_Ticket_BookingAPI.DAL;
using Movie_Ticket_BookingAPI.DTO.SeatDto;
using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeatController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SeatController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<IActionResult> GetSeats([FromQuery] int?screeningId)
        {
            var query = _context.Seats.AsQueryable();

            if(screeningId.HasValue)
                query= query.Where(m=>m.ScreeningId == screeningId.Value);
            var seat = await query.ToListAsync();

            return Ok(seat);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetSeat(int id)
        {
            var seat = await _context.Seats.FindAsync(id);

            if (seat is null)
                return NotFound($"{id} idli seat yoxdur");

            var result = new ResultSeatDto
            {
                Id = seat.Id,
                ScreeningId = seat.ScreeningId,
                SeatNumber = seat.SeatNumber,
                IsBooked = seat.IsBooked,
            };

            return Ok(result);
        }

        [HttpPost]

        public async Task<IActionResult> CreateSeat(CreateSeatDto dto)
        {

            var seat = new Seat
            {
                ScreeningId = dto.ScreeningId,
                SeatNumber = dto.SeatNumber,
                IsBooked = dto.IsBooked,
            };

            await _context.Seats.AddAsync(seat);
            await _context.SaveChangesAsync();

            var result = new ResultSeatDto
            {
                Id = seat.Id,
                ScreeningId = seat.ScreeningId,
                SeatNumber = seat.SeatNumber,
                IsBooked = seat.IsBooked,
            };

            return CreatedAtAction(nameof(GetSeat), new {id=seat.Id}, result);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateSeat(int id,UpdateSeatDto dto)
        {
            var seat = await _context.Seats.FindAsync(id);

            if (seat is null)
                return NotFound($"{id} idli seat yoxdur");

            seat.IsBooked = dto.IsBooked;

            await _context.SaveChangesAsync();

            var result = new ResultSeatDto
            {
                Id = seat.Id,
                ScreeningId = seat.ScreeningId,
                SeatNumber = seat.SeatNumber,
                IsBooked = seat.IsBooked,
            };

            return Ok(result);
        }
    }
}
