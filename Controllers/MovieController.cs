using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie_Ticket_BookingAPI.DAL;
using Movie_Ticket_BookingAPI.DTO.MovieDto;
using Movie_Ticket_BookingAPI.Models;
using System.Globalization;

namespace Movie_Ticket_BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MovieController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<IActionResult> GetMovies(
            [FromQuery] string? title,
            [FromQuery] decimal? minDuration,
            [FromQuery] decimal? maxDuration,
            [FromQuery] decimal? minRating)
            
        {


            var query =  _context.Movies.AsQueryable();


            if(!string.IsNullOrEmpty(title) )
            {
                query=query.Where(m=>m.Title.Contains(title));
            }

            if (minDuration.HasValue)
            {
               query=query.Where(m=>m.Duration>=minDuration.Value);
            }

            if (maxDuration.HasValue)
            {
                query = query.Where(m => m.Duration <= maxDuration.Value);
            }

            if(minRating.HasValue) 
                query=query.Where(m=>m.Rating>=minRating.Value);    

            var movies = await query
                .Select(m => new ResultMovieDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Description = m.Description,
                    Duration = m.Duration,
                    Rating = m.Rating,
                    Screenings = m.Screenings.Select(m => new ResultMovieScreeningDto
                    {
                        MovieId = m.MovieId,
                        CinemaId = m.CinemaId,
                        StartTime = m.StartTime

                    }).ToList(),
                    Reviews=m.Reviews.Select(m=>new ResultMovieReviewDto
                    {
                        Id=m.Id,
                        MovieId=m.MovieId,
                        Score=m.Score,
                        Comment=m.Comment,
                    }).ToList(),
                   
                }).ToListAsync();

            return Ok(movies);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetMovie(int id)
        {
            var movie = await _context.Movies
                .Include(m => m.Screenings).Include(m=>m.Reviews).FirstOrDefaultAsync(m => m.Id == id);

            if (movie is null)
                return NotFound($"{id} idli movie yoxdur");

            var result = new ResultMovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Description = movie.Description,
                Duration = movie.Duration,
                Rating = movie.Rating,
                Screenings = movie.Screenings.Select(m => new ResultMovieScreeningDto
                {
                    MovieId = m.MovieId,
                    CinemaId = m.CinemaId,
                    StartTime = m.StartTime

                }).ToList(),
                Reviews=movie.Reviews.Select(m=>new ResultMovieReviewDto
                {
                    Id=m.Id,
                    MovieId=m.MovieId,
                    Score= m.Score,
                    Comment=m.Comment,

                }).ToList()
            };

            return Ok(result);
        }

        [HttpPost]

        public async Task<IActionResult> CreateMovie(CreateMovieDto dto)
        {
            var movie = new Movie
            {
                Title = dto.Title,
                Description = dto.Description,
                Duration = dto.Duration,
            };

            await _context.Movies.AddAsync(movie);
            await _context.SaveChangesAsync();
           

            var result = new ResultMovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Description = movie.Description,
                Duration = movie.Duration,
                Screenings = movie.Screenings.Select(m => new ResultMovieScreeningDto
                {
                    MovieId = m.MovieId,
                    CinemaId = m.CinemaId,
                    StartTime = m.StartTime
                }).ToList(),
                Reviews= movie.Reviews.Select(m=>new ResultMovieReviewDto
                {
                    Id=movie.Id,
                    MovieId=m.MovieId,
                    Score = m.Score,
                    Comment = m.Comment,
                }).ToList()
            };

            return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, result);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateMovie(int id, UpdateMovieDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var movie = await _context.Movies.Include(m => m.Screenings).Include(m=>m.Reviews).FirstOrDefaultAsync(m => m.Id == id);
            if (movie is null)
                return NotFound($"{id} idli movie yoxdur");

            movie.Title = dto.Title;
            movie.Description = dto.Description;
            movie.Duration = dto.Duration;

            await _context.SaveChangesAsync();

            var result = new ResultMovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Description = movie.Description,
                Duration = movie.Duration,
                Screenings = movie.Screenings.Select(m => new ResultMovieScreeningDto
                {
                    MovieId = m.MovieId,
                    CinemaId = m.CinemaId,
                    StartTime = m.StartTime
                }).ToList(),
                Reviews=movie.Reviews.Select(m=>new ResultMovieReviewDto
                {
                    Id=m.Id,
                    MovieId=m.MovieId,
                    Score=m.Score,
                    Comment=m.Comment,
                }).ToList()
            };

            return Ok(result);

        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteMovie(int id)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie is null)
                return NotFound($"{id} idli movie yoxdur");


            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();

            
            return NoContent();
        }
    }
}
