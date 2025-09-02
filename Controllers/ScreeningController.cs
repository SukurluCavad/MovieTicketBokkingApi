using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie_Ticket_BookingAPI.DAL;
using Movie_Ticket_BookingAPI.DTO.ScreeningDto;
using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScreeningController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ScreeningController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<IActionResult> GetScreenings([FromQuery] int?movieId,[FromQuery]int?cinemaId)
        {

            var query= _context.Screenings.Include(s=>s.Seats).AsQueryable();

            if (movieId.HasValue)
                query = query.Where(m => m.MovieId == movieId.Value);

            if(cinemaId.HasValue)
                query=query.Where(m=>m.CinemaId==cinemaId.Value);

            var screenings = await query
                .Select(s => new ResultScreeningDto
                {
                    Id= s.Id,
                    MovieId = s.MovieId,
                    CinemaId = s.CinemaId,
                    StartTime = s.StartTime,
                    Seats=s.Seats.Select(s=>new ResultScreeningSeatDto
                    {
                        ScreeningId = s.ScreeningId,
                        SeatNumber = s.SeatNumber,
                        IsBooked = s.IsBooked,
                    }).ToList()

                }).ToListAsync();

            return Ok(screenings);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetScreening(int id)
        {
            var screen=await _context.Screenings
                .Include(s=>s.Seats).FirstOrDefaultAsync(s=>s.Id==id);

            if (screen == null)
                return NotFound($"{id} idli screening yoxdur");


            var result = new ResultScreeningDto
            {
                Id = screen.Id,
                MovieId = screen.MovieId,
                CinemaId = screen.CinemaId,
                StartTime = screen.StartTime,
                Seats = screen.Seats.Select(s => new ResultScreeningSeatDto
                {
                    ScreeningId = s.ScreeningId,
                    SeatNumber = s.SeatNumber,
                    IsBooked = s.IsBooked,
                }).ToList()
            };

            return Ok(result);
        }

        [HttpPost]

        public async Task<IActionResult> CreateScreening(CreateScreeningDto dto)
        {
            var screen = new Screening
            {
                MovieId = dto.MovieId,
                CinemaId = dto.CinemaId
            };
            await _context.Screenings.AddAsync(screen); 

            await _context.SaveChangesAsync();

            var result = new ResultScreeningDto
            {
                Id = screen.Id,
                MovieId = screen.MovieId,
                CinemaId = screen.CinemaId,
                StartTime = screen.StartTime,
                Seats = screen.Seats.Select(s => new ResultScreeningSeatDto
                {
                    ScreeningId = s.ScreeningId,
                    SeatNumber = s.SeatNumber,
                    IsBooked = s.IsBooked,
                }).ToList()
            };

            return CreatedAtAction(nameof(GetScreening), new {id=screen.Id}, result);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateScreening(int id,UpdateScreeningDto dto)
        {
            if(id!=dto.Id)
                return BadRequest();

            var screen= await _context.Screenings
                .Include(s=>s.Seats).FirstOrDefaultAsync(s=>s.Id==id);  

            if(screen is null)
                return NotFound($"{id} idli screening yoxdur");

            screen.MovieId= dto.MovieId;
            screen.CinemaId= dto.CinemaId;
            screen.StartTime= dto.StartTime;

            await _context.SaveChangesAsync();

            var result = new ResultScreeningDto
            {
                Id = screen.Id,
                MovieId = screen.MovieId,
                CinemaId = screen.CinemaId,
                StartTime = screen.StartTime,
                Seats = screen.Seats.Select(s => new ResultScreeningSeatDto
                {
                    ScreeningId = s.ScreeningId,
                    SeatNumber = s.SeatNumber,
                    IsBooked = s.IsBooked,
                }).ToList()
            };

            return Ok(result);
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteScreening(int id)
        {
            var screen = await _context.Screenings.FindAsync(id);

            if (screen is null)
                return NotFound($"{id} idli screening yoxdur");

            _context.Screenings.Remove(screen);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
