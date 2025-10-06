using Microsoft.EntityFrameworkCore;
using NationalPark1.Models;

namespace NationalPark1.Data
{
    public class Applicationdbncontext:DbContext
    {
        public Applicationdbncontext(DbContextOptions<Applicationdbncontext> options):base(options)
        {
            
        }
        public DbSet<NationalPark> NationalParks { get; set; }
        public DbSet<Trail> Trails { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Booking> Bookings { get; set; }
    }
}
