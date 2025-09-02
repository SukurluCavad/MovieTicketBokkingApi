using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie_Ticket_BookingAPI.DAL;
using Movie_Ticket_BookingAPI.DTO.ReviewDto;
using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReviewController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("movie/{id}")]

        public async Task<IActionResult> GetReviewsByMovie(int id)
        {

            var movie = await _context.Movies
                .Include(m => m.Reviews).FirstOrDefaultAsync(m => m.Id == id);

            if (movie is null)
                return NotFound($"{id} idli movie yoxdur");


            var result = movie.Reviews.Select(m => new ResultReviewDto
            {
                Id = m.Id,
                MovieId = m.MovieId,
                Score = m.Score,
                Comment = m.Comment,

            });

            return Ok(result);
        }

        [HttpPost]

        public async Task<IActionResult> CreateReview(CreateReviewDto dto)
        {
            var review = new Review
            {
                MovieId = dto.MovieId,
                Score = dto.Score,
                Comment = dto.Comment,
            };

            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
            var movie = await _context.Movies
        .Include(m => m.Reviews)
        .FirstOrDefaultAsync(m => m.Id == dto.MovieId);

            if (movie != null)
            {
                movie.Rating = movie.Reviews.Any()
                    ? (decimal)movie.Reviews.Average(r => r.Score)
                    : 0;

                await _context.SaveChangesAsync();
            }

            var result = new ResultReviewDto
            {
                Id = review.Id,
                MovieId = review.MovieId,
                Score = review.Score,
                Comment = review.Comment,
            };


            return CreatedAtAction(nameof(GetReviewsByMovie), new { id = review.MovieId }, result);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateReview(int id,UpdateReviewDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
                return NotFound($"{id} idli review yoxdur");

            review.MovieId=dto.MovieId;
            review.Score=dto.Score;
            review.Comment=dto.Comment;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);

            if (review == null)
                return NotFound($"{id} idli review yoxdur");

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return NoContent();
        }


    }
}
