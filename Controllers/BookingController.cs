using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie_Ticket_BookingAPI.DAL;
using Movie_Ticket_BookingAPI.DTO.BookingDto;
using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BookingController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<IActionResult> GetBookings([FromQuery] int? userId)
        {
            var query = _context.Bookings.AsQueryable();

            if(userId.HasValue)
                query=query.Where(m=>m.UserId==userId.Value);
            var bookings = await query.ToListAsync();

            return Ok(bookings);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking is null)
                return NotFound($"{id} idli booking yoxdur");

            var result = new ResultBookingDto
            {
                Id = booking.Id,
                UserId = booking.UserId,
                SeatId = booking.SeatId,
                BookingDate = booking.BookingDate,
                Status = booking.Status,
            };

            return Ok(result);
        }

        [HttpPost]

        public async Task<IActionResult> CreateBooking(CreateBookingDto dto)
        {
            var booking = new Booking
            {
                UserId = dto.UserId,
                SeatId = dto.SeatId,
                Status = dto.Status,
            };

            await _context.Bookings.AddAsync(booking);
            await _context.SaveChangesAsync();

            var result = new ResultBookingDto
            {
                Id = booking.Id,
                UserId = booking.UserId,
                SeatId = booking.SeatId,
                BookingDate = booking.BookingDate,
                Status = booking.Status,
            };

            return CreatedAtAction(nameof(GetBooking), new {id=booking.Id}, result);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateBooking(int id,UpdateBookingDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var booking= await _context.Bookings.FindAsync(id);

            if (booking is null)
                return NotFound($"{id} idli booking yoxdur");


            booking.UserId=dto.UserId;
            booking.SeatId=dto.SeatId;
            booking.Status=dto.Status;
            await _context.SaveChangesAsync();

            var result = new ResultBookingDto
            {
                Id = booking.Id,
                UserId = booking.UserId,
                SeatId = booking.SeatId,
                BookingDate = booking.BookingDate,
                Status = booking.Status,
            };

            return Ok(result);
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking is null)
                return NotFound($"{id} idli booking yoxdur");

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
