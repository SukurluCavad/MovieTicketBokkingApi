using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie_Ticket_BookingAPI.DAL;
using Movie_Ticket_BookingAPI.DTO.CinemaDto;
using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CinemaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CinemaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<IActionResult> GetCinemas()
        {
            var cinemas = await _context.Cinemas
                .Include(c => c.Screenings).Select(c => new ResultCinemaDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Location = c.Location,
                    Screenings = c.Screenings.Select(c => new ResultCinemaScreeningDto
                    {
                        MovieId = c.MovieId,
                        CinemaId = c.CinemaId,
                        StartTime = c.StartTime,

                    }).ToList()

                }).ToListAsync();

            return Ok(cinemas);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetCinema(int id)
        {
            var cinema = await _context.Cinemas
                .Include(c => c.Screenings).FirstOrDefaultAsync(c => c.Id == id);

            if (cinema is null)
                return NotFound($"{id} idli cinema yoxdur");

            var result = new ResultCinemaDto
            {
                Id = cinema.Id,
                Name = cinema.Name,
                Location = cinema.Location,
                Screenings = cinema.Screenings.Select(c => new ResultCinemaScreeningDto
                {
                    MovieId = c.MovieId,
                    CinemaId = c.CinemaId,
                    StartTime = c.StartTime,
                }).ToList()
            };

            return Ok(result);
        }

        [HttpPost]

        public async Task<IActionResult> CreateCinema(CreateCinemaDto dto)
        {
            var cinema = new Cinema
            {
                Name = dto.Name,
                Location = dto.Location,
            };

            await _context.Cinemas.AddAsync(cinema);
            await _context.SaveChangesAsync();
            var result = new ResultCinemaDto
            {
                Id = cinema.Id,
                Name = cinema.Name,
                Location = cinema.Location,
                Screenings = cinema.Screenings.Select(c => new ResultCinemaScreeningDto
                {
                    MovieId = c.MovieId,
                    CinemaId = c.CinemaId,
                    StartTime = c.StartTime
                }).ToList()
            };

            return CreatedAtAction(nameof(GetCinema), new { id = cinema.Id }, result);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateCinema(int id,UpdateCinemaDto dto)
        {
            if(id!=dto.Id)
                return BadRequest();

            var cinema = await _context.Cinemas.Include(c => c.Screenings).FirstOrDefaultAsync(c => c.Id == id);

            if (cinema is null)
                return NotFound($"{id} idli cinema yoxdur");

            cinema.Name = dto.Name; 
            cinema.Location = dto.Location;
            await _context.SaveChangesAsync();

            var result = new ResultCinemaDto
            {
                Id = cinema.Id,
                Name = cinema.Name,
                Location = cinema.Location,
                Screenings = cinema.Screenings.Select(c => new ResultCinemaScreeningDto
                {
                    MovieId = c.MovieId,
                    CinemaId = c.CinemaId,
                    StartTime = c.StartTime,
                }).ToList()
            };

            return Ok(result);  

        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteCinema(int id)
        {
            var cinema = await _context.Cinemas.FindAsync(id);

            if (cinema is null)
                return NotFound($"{id} idli cinema yoxdur");

            _context.Cinemas.Remove(cinema);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
