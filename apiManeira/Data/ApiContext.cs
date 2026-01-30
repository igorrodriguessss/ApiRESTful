using Microsoft.EntityFrameworkCore;
using api.Models;
namespace api.Data
{
    public class ApiContext : DbContext
    {
        public DbSet<HotelBooking> bookings { get; set; }
        public ApiContext(DbContextOptions<ApiContext> options) : base(options)
        {
        }
        public DbSet<HotelBooking> HotelBookings { get; set; }
    }
}
