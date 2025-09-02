using Microsoft.EntityFrameworkCore;
using Movie_Ticket_BookingAPI.Models;

namespace Movie_Ticket_BookingAPI.DAL
{
    public class AppDbContext:DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) 
        {
            
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Cinema> Cinemas { get; set; }
        public DbSet<Screening> Screenings { get; set; }
        public DbSet<Seat> Seats{ get; set; }
        public DbSet<Booking>Bookings { get; set; }
        public DbSet<Review> Reviews { get; set; }
    }
}
